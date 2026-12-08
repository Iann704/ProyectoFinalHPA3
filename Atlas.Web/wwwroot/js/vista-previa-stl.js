import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { STLLoader } from 'three/addons/loaders/STLLoader.js';

const canvas = document.getElementById('stl-preview');
const archivo = document.getElementById('ArchivoStl');
const cotizacion = document.getElementById('cotizacion');
if (!canvas || !archivo || !cotizacion) throw new Error('Falta la vista previa');

const vacio = document.getElementById('preview-empty');
const meta = document.getElementById('preview-meta');
const btnWire = document.getElementById('btn-wire');
const btnReset = document.getElementById('btn-reset');

const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, alpha: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
const scene = new THREE.Scene();
const camera = new THREE.PerspectiveCamera(45, 1, 0.1, 5000);
const controls = new OrbitControls(camera, canvas);
controls.enableDamping = true;
scene.add(new THREE.AmbientLight(0xffffff, 0.7));
const dir = new THREE.DirectionalLight(0xffffff, 0.85);
dir.position.set(1, 1.4, 0.8);
scene.add(dir);

const loader = new STLLoader();
let mesh = null;
let wire = false;
const initial = { target: new THREE.Vector3(), position: new THREE.Vector3() };

function resize() {
  const parent = canvas.parentElement;
  const w = parent.clientWidth;
  const h = parent.clientHeight;
  if (w === 0 || h === 0) return;
  renderer.setSize(w, h, false);
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
}

function fit(geometry) {
  geometry.computeBoundingBox();
  const size = new THREE.Vector3();
  const center = new THREE.Vector3();
  geometry.boundingBox.getSize(size);
  geometry.boundingBox.getCenter(center);
  geometry.translate(-center.x, -center.y, -center.z);
  const maxDim = Math.max(size.x, size.y, size.z) || 1;
  const dist = maxDim * 2.2;
  camera.position.set(dist * 0.7, dist * 0.55, dist * 0.9);
  controls.target.set(0, 0, 0);
  controls.update();
  initial.position.copy(camera.position);
  initial.target.copy(controls.target);
}

function mensaje(texto) {
  if (!vacio) return;
  vacio.hidden = false;
  vacio.textContent = texto;
}

// Misma medida que StlReader, y la misma escala que OrientacionStl si el archivo viene en metros.
function medir(pos) {
  let volumen = 0;
  let area = 0;
  let minX = Infinity, minY = Infinity, minZ = Infinity;
  let maxX = -Infinity, maxY = -Infinity, maxZ = -Infinity;
  const tris = pos.length / 9;
  for (let t = 0; t < tris; t++) {
    const s = t * 9;
    const ax = pos[s], ay = pos[s + 1], az = pos[s + 2];
    const bx = pos[s + 3], by = pos[s + 4], bz = pos[s + 5];
    const cx = pos[s + 6], cy = pos[s + 7], cz = pos[s + 8];
    const ux = bx - ax, uy = by - ay, uz = bz - az;
    const vx = cx - ax, vy = cy - ay, vz = cz - az;
    const crx = uy * vz - uz * vy;
    const cry = uz * vx - ux * vz;
    const crz = ux * vy - uy * vx;
    const len = Math.hypot(crx, cry, crz);
    area += len * 0.5;
    volumen += ax * (by * cz - bz * cy) - ay * (bx * cz - bz * cx) + az * (bx * cy - by * cx);
    for (let v = 0; v < 3; v++) {
      const x = pos[s + v * 3], y = pos[s + v * 3 + 1], z = pos[s + v * 3 + 2];
      if (x < minX) minX = x;
      if (x > maxX) maxX = x;
      if (y < minY) minY = y;
      if (y > maxY) maxY = y;
      if (z < minZ) minZ = z;
      if (z > maxZ) maxZ = z;
    }
  }
  const ancho = maxX - minX;
  const profundo = maxY - minY;
  const alto = maxZ - minZ;
  const escala = Math.max(ancho, profundo, alto) < 2 ? 1000 : 1;
  const alCubo = escala * escala * escala;
  return {
    ancho: ancho * escala,
    profundo: profundo * escala,
    alto: alto * escala,
    volumenMm3: Math.abs(volumen) / 6 * alCubo,
    areaMm2: area * escala * escala,
    triangulos: tris
  };
}

function mm(n) {
  return n.toLocaleString('es-CO', { maximumFractionDigits: 2 }) + ' mm';
}

function mostrar(medidas) {
  document.getElementById('meta-ancho').textContent = mm(medidas.ancho);
  document.getElementById('meta-profundo').textContent = mm(medidas.profundo);
  document.getElementById('meta-alto').textContent = mm(medidas.alto);
  document.getElementById('meta-solido').textContent = (medidas.volumenMm3 / 1000).toLocaleString('es-CO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  }) + ' cm³';
  if (meta) meta.hidden = false;
  cotizacion.dataset.volumenMm3 = String(medidas.volumenMm3);
  cotizacion.dataset.areaMm2 = String(medidas.areaMm2);
  delete cotizacion.dataset.pendiente;
  cotizacion.dispatchEvent(new Event('atlas-medidas'));
}

function cargar(buffer) {
  let geometry;
  try {
    geometry = loader.parse(buffer);
  } catch {
    mensaje('No se pudo leer el archivo STL.');
    return;
  }
  const posiciones = geometry.attributes.position?.array;
  if (!posiciones || posiciones.length < 9) {
    geometry.dispose();
    mensaje('El archivo no es un STL válido (sin triángulos).');
    return;
  }
  const medidas = medir(posiciones);
  if (mesh) {
    scene.remove(mesh);
    mesh.geometry.dispose();
    mesh.material.dispose();
  }
  geometry.rotateX(-Math.PI / 2);
  geometry.computeVertexNormals();
  mesh = new THREE.Mesh(geometry, new THREE.MeshStandardMaterial({
    color: 0x314595,
    metalness: 0.05,
    roughness: 0.55,
    wireframe: wire
  }));
  scene.add(mesh);
  fit(geometry);
  resize();
  if (vacio) vacio.hidden = true;
  if (btnWire) btnWire.disabled = false;
  if (btnReset) btnReset.disabled = false;
  mostrar(medidas);
}

archivo.addEventListener('change', () => {
  const file = archivo.files && archivo.files[0];
  if (!file) return;
  if (!file.name.toLowerCase().endsWith('.stl')) {
    mensaje('Solo se permiten archivos .stl.');
    return;
  }
  if (file.size > 50 * 1024 * 1024) {
    mensaje('El archivo no puede superar 50 MB.');
    return;
  }
  file.arrayBuffer().then(cargar).catch(() => mensaje('No se pudo leer el archivo.'));
});

btnWire?.addEventListener('click', () => {
  if (!mesh) return;
  wire = !wire;
  mesh.material.wireframe = wire;
});

btnReset?.addEventListener('click', () => {
  camera.position.copy(initial.position);
  controls.target.copy(initial.target);
  controls.update();
});

window.addEventListener('resize', resize);
resize();

(function animate() {
  requestAnimationFrame(animate);
  controls.update();
  renderer.render(scene, camera);
})();
