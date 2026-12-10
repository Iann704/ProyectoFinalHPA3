// Misma cuenta que CotizacionImpresion.Calcular.
const root = document.getElementById('cotizacion');
if (root) {
  const campos = ['relleno', 'pared', 'precioKg', 'horas', 'minutos', 'vatios', 'tarifa', 'hora', 'margen'];
  const clave = 'atlas-cotizacion-supuestos';
  const material = document.getElementById('material');

  try {
    const guardado = JSON.parse(sessionStorage.getItem(clave) || 'null');
    if (guardado) {
      for (const id of campos) {
        const el = document.getElementById(id);
        if (el && Number.isFinite(Number(guardado[id]))) el.value = guardado[id];
      }
      if (material && typeof guardado.material === 'string' && [...material.options].some(o => o.value === guardado.material))
        material.value = guardado.material;
    }
  } catch { /* sessionStorage no disponible */ }

  const num = (id, defecto) => {
    const valor = Number(document.getElementById(id).value);
    return Number.isFinite(valor) ? valor : defecto;
  };

  const campoPrecio = () => document.getElementById('precio-catalogo') || document.getElementById('Precio');

  if (root.dataset.autocompletar === 'true') {
    campoPrecio()?.addEventListener('input', (e) => {
      if (e.isTrusted) root.dataset.precioTocado = 'true';
    });
  }

  const dinero = (valor) => '$ ' + valor.toLocaleString('es-CO', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  });

  const tiempo = (horas) => {
    const totalMin = Math.round(horas * 60);
    const h = Math.floor(totalMin / 60);
    const m = totalMin % 60;
    return h === 0 ? m + ' min' : h + ' h ' + m + ' min';
  };

  let precioSugerido = 0;

  function lineasVacias() {
    for (const id of ['linea-filamento', 'linea-tiempo', 'linea-energia', 'linea-maquina', 'linea-costo', 'linea-sugerido']) {
      const el = document.getElementById(id);
      if (el) el.textContent = '—';
    }
    const usar = document.getElementById('usar-precio');
    if (usar) usar.disabled = true;
  }

  function recalcular() {
    const data = {};
    for (const id of campos) data[id] = document.getElementById(id).value;
    if (material) data.material = material.value;
    try { sessionStorage.setItem(clave, JSON.stringify(data)); } catch { /* ignore */ }

    const espera = document.getElementById('espera-stl');
    const aviso = document.getElementById('aviso-solido');
    if (root.dataset.pendiente === 'true') {
      if (espera) espera.hidden = false;
      if (aviso) aviso.hidden = true;
      lineasVacias();
      return;
    }
    if (espera) espera.hidden = true;

    const solidoMm3 = Number(root.dataset.volumenMm3) || 0;
    const areaMm2 = Number(root.dataset.areaMm2) || 0;
    const relleno = Math.min(100, Math.max(0, num('relleno', 20))) / 100;
    const pared = Math.max(0, num('pared', 1.2));
    const precioKg = Math.max(0, num('precioKg', 85000));
    const densidadDato = Number(material?.selectedOptions[0]?.dataset.densidad);
    const densidad = Number.isFinite(densidadDato) ? Math.max(0, densidadDato) : 1.24;
    const horas = Math.max(0, num('horas', 1)) + Math.max(0, num('minutos', 0)) / 60;
    const vatios = Math.max(0, num('vatios', 120));
    const tarifa = Math.max(0, num('tarifa', 900));
    const hora = Math.max(0, num('hora', 5000));
    const margen = Math.max(0, num('margen', 40)) / 100;

    const confiable = solidoMm3 >= 1;
    const cascara = areaMm2 * pared;
    const filamentoMm3 = confiable
      ? Math.min(solidoMm3, cascara) + Math.max(0, solidoMm3 - cascara) * relleno
      : cascara;

    const red = (valor) => Math.round(valor * 100 + 1e-8) / 100;
    const gramos = filamentoMm3 / 1000 * densidad;
    const costoFilamento = red(gramos / 1000 * precioKg);
    const costoEnergia = red(horas * (vatios / 1000) * tarifa);
    const costoMaquina = red(horas * hora);
    const costoExacto = (gramos / 1000 * precioKg) + (horas * (vatios / 1000) * tarifa) + (horas * hora);
    precioSugerido = red(costoExacto * (1 + margen));

    document.getElementById('linea-filamento').textContent = red(gramos).toLocaleString('es-CO', {
      minimumFractionDigits: 2,
      maximumFractionDigits: 2
    }) + ' g · ' + dinero(costoFilamento);
    document.getElementById('linea-tiempo').textContent = tiempo(horas);
    document.getElementById('linea-energia').textContent = dinero(costoEnergia);
    document.getElementById('linea-maquina').textContent = dinero(costoMaquina);
    document.getElementById('linea-costo').textContent = dinero(red(costoExacto));
    document.getElementById('linea-sugerido').textContent = dinero(precioSugerido);
    document.getElementById('usar-precio').disabled = precioSugerido <= 0;

    if (aviso) aviso.hidden = confiable;
    if (root.dataset.autocompletar === 'true' && root.dataset.precioTocado !== 'true' && precioSugerido > 0) {
      const precio = campoPrecio();
      if (precio) precio.value = precioSugerido.toFixed(2);
    }
  }

  for (const id of campos) document.getElementById(id).addEventListener('input', recalcular);
  material?.addEventListener('change', recalcular);
  document.getElementById('usar-precio').addEventListener('click', () => {
    const precio = campoPrecio();
    if (!precio || precioSugerido <= 0) return;
    precio.value = precioSugerido.toFixed(2);
  });
  root.addEventListener('atlas-medidas', recalcular);
  recalcular();
}
