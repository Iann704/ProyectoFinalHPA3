import * as THREE from 'three';
import { OrbitControls } from 'three/addons/controls/OrbitControls.js';
import { STLLoader } from 'three/addons/loaders/STLLoader.js';

const canvas = document.getElementById('stl-viewer');
if (!canvas) throw new Error('No se encontró #stl-viewer');

const cfg = canvas.dataset;
const stlUrl = cfg.stlUrl;
const guardarUrl = cfg.guardarUrl;
const token = cfg.token;
const necesitaMiniatura = cfg.necesitaMiniatura === 'true';

const renderer = new THREE.WebGLRenderer({ canvas, antialias: true, preserveDrawingBuffer: true, alpha: true });
renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));

const scene = new THREE.Scene();
const camera = new THREE.PerspectiveCamera(45, 1, 0.1, 5000);
const controls = new OrbitControls(camera, canvas);
controls.enableDamping = true;

scene.add(new THREE.AmbientLight(0xffffff, 0.7));
const dir = new THREE.DirectionalLight(0xffffff, 0.85);
dir.position.set(1, 1.4, 0.8);
scene.add(dir);

let mesh = null;

function colorElegido() {
  const input = document.getElementById('color-impresion');
  const hex = input instanceof HTMLInputElement && input.value ? input.value : cfg.color;
  return /^#[0-9a-fA-F]{6}$/.test(hex || '') ? hex : '#314595';
}
let wire = false;
const initial = { target: new THREE.Vector3(), position: new THREE.Vector3() };

function resize() {
  const parent = canvas.parentElement;
  const w = parent.clientWidth;
  const h = parent.clientHeight;
  renderer.setSize(w, h, false);
  camera.aspect = w / h;
  camera.updateProjectionMatrix();
}

function fit(geometry) {
  geometry.computeBoundingBox();
  const box = geometry.boundingBox;
  const size = new THREE.Vector3();
  const center = new THREE.Vector3();
  box.getSize(size);
  box.getCenter(center);
  geometry.translate(-center.x, -center.y, -center.z);

  const maxDim = Math.max(size.x, size.y, size.z) || 1;
  const dist = maxDim * 2.2;
  camera.position.set(dist * 0.7, dist * 0.55, dist * 0.9);
  controls.target.set(0, 0, 0);
  controls.update();
  initial.position.copy(camera.position);
  initial.target.copy(controls.target);
}

new STLLoader().load(stlUrl, (geometry) => {
  // Los STL de impresión traen Z hacia arriba; el visor usa Y.
  geometry.rotateX(-Math.PI / 2);
  geometry.computeVertexNormals();
  const material = new THREE.MeshStandardMaterial({
    color: colorElegido(),
    metalness: 0.05,
    roughness: 0.55
  });
  mesh = new THREE.Mesh(geometry, material);
  scene.add(mesh);
  fit(geometry);
  resize();
  if (necesitaMiniatura) {
    requestAnimationFrame(() => {
      requestAnimationFrame(() => capturarMiniatura());
    });
  }
}, undefined, () => {
  const ctx = canvas.getContext('2d');
  if (ctx) {
    ctx.fillStyle = '#475569';
    ctx.font = '16px Plus Jakarta Sans';
    ctx.fillText('No se pudo cargar el STL', 24, 40);
  }
});

document.getElementById('color-impresion')?.addEventListener('input', (e) => {
  if (mesh && e.target instanceof HTMLInputElement)
    mesh.material.color.set(e.target.value);
});

document.getElementById('btn-wire')?.addEventListener('click', () => {
  if (!mesh) return;
  wire = !wire;
  mesh.material.wireframe = wire;
});

document.getElementById('btn-reset')?.addEventListener('click', () => {
  camera.position.copy(initial.position);
  controls.target.copy(initial.target);
  controls.update();
});

function capturarMiniatura() {
  try {
    const copia = document.createElement('canvas');
    copia.width = canvas.width;
    copia.height = canvas.height;
    const ctx = copia.getContext('2d');
    ctx.fillStyle = '#EEF1FA';
    ctx.fillRect(0, 0, copia.width, copia.height);
    ctx.drawImage(canvas, 0, 0);
    copia.toBlob(async (blob) => {
      if (!blob) return;
      const fd = new FormData();
      fd.append('imagen', blob, 'preview.png');
      fd.append('__RequestVerificationToken', token);
      await fetch(guardarUrl, { method: 'POST', body: fd, credentials: 'same-origin' });
    }, 'image/png');
  } catch {
    /* ignore */
  }
}

window.addEventListener('resize', resize);
resize();

(function animate() {
  requestAnimationFrame(animate);
  controls.update();
  renderer.render(scene, camera);
})();
