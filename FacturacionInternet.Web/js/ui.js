// Utilidades de interfaz: formato, tablas, modales y avisos.
const $ = (sel, raiz = document) => raiz.querySelector(sel);
const $$ = (sel, raiz = document) => [...raiz.querySelectorAll(sel)];

/** Escapa texto para insertarlo de forma segura en HTML (evita XSS). */
function esc(valor) {
  return String(valor ?? '').replace(/[&<>"']/g, c =>
    ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[c]));
}

const formatoMoneda = new Intl.NumberFormat('es-DO', { style: 'currency', currency: 'DOP' });
const dinero = n => formatoMoneda.format(n ?? 0);

function fecha(iso) {
  if (!iso) return '';
  const [a, m, d] = String(iso).slice(0, 10).split('-');
  return `${d}/${m}/${a}`;
}

function insignia(estado) {
  return `<span class="insignia ${esc(String(estado).toLowerCase())}">${esc(estado)}</span>`;
}

function aviso(mensaje, tipo = 'ok') {
  const div = document.createElement('div');
  div.className = 'aviso ' + tipo;
  div.textContent = mensaje;
  $('#toasts').appendChild(div);
  setTimeout(() => div.remove(), 4000);
}

/** Ejecuta una acción, muestra un aviso y recarga la vista. */
async function ejecutar(accion, mensajeOk, recargar) {
  try {
    await accion();
    if (mensajeOk) aviso(mensajeOk);
    if (recargar) await recargar();
  } catch (e) {
    aviso(e.message, 'error');
  }
}

function encabezado(titulo, subtitulo, botones = '') {
  return `<header class="encabezado"><div><h1>${esc(titulo)}</h1><p>${esc(subtitulo)}</p></div><div class="acciones">${botones}</div></header>`;
}

/** Dibuja una tabla. cols: [{t: título, f: fila => html, cls}] */
function tabla(cols, filas, vacio, atributosFila = () => '') {
  if (!filas.length) return `<div class="vacio">${esc(vacio)}</div>`;
  const cabecera = cols.map(c => `<th class="${c.cls || ''}">${esc(c.t)}</th>`).join('');
  const cuerpo = filas.map(f =>
    `<tr ${atributosFila(f)}>${cols.map(c => `<td class="${c.cls || ''}">${c.f(f)}</td>`).join('')}</tr>`).join('');
  return `<div class="tabla-wrap"><table><thead><tr>${cabecera}</tr></thead><tbody>${cuerpo}</tbody></table></div>`;
}

/** Activa el buscador (#buscar) y el filtro por estado (#filtro-estado) si existen. */
function activarFiltros() {
  const q = $('#buscar'), est = $('#filtro-estado');
  const aplicar = () => {
    const texto = (q?.value || '').toLowerCase(), estado = est?.value || '';
    $$('tbody tr').forEach(tr => {
      tr.hidden = !(tr.textContent.toLowerCase().includes(texto) && (!estado || tr.dataset.estado === estado));
    });
  };
  q?.addEventListener('input', aplicar);
  est?.addEventListener('change', aplicar);
}

function campo(etiqueta, nombre, valor = '', { type = 'text', requerido = true, extra = '' } = {}) {
  return `<label class="campo"><span>${esc(etiqueta)}</span>
    <input name="${nombre}" type="${type}" value="${esc(valor)}" ${requerido ? 'required' : ''} ${extra}></label>`;
}

function selector(etiqueta, nombre, opciones, seleccionado = '', extra = '') {
  const ops = opciones.map(o =>
    `<option value="${esc(o.valor)}" ${String(o.valor) === String(seleccionado) ? 'selected' : ''}>${esc(o.texto)}</option>`).join('');
  return `<label class="campo"><span>${esc(etiqueta)}</span><select name="${nombre}" ${extra}>${ops}</select></label>`;
}

/** Abre una ventana modal con un formulario. onGuardar recibe los datos del formulario. */
function abrirModal({ titulo, html, textoGuardar = 'Guardar', onGuardar, alAbrir }) {
  const dlg = $('#modal');
  dlg.innerHTML = `<form>
      <header><h3>${esc(titulo)}</h3><button type="button" class="cerrar" data-cerrar>✕</button></header>
      <div class="modal-cuerpo">${html}</div>
      <p class="error-modal" hidden></p>
      <footer><button type="button" class="btn sec" data-cerrar>Cancelar</button>
              <button type="submit" class="btn">${esc(textoGuardar)}</button></footer>
    </form>`;
  $$('[data-cerrar]', dlg).forEach(b => b.onclick = () => dlg.close());
  const form = $('form', dlg);
  form.onsubmit = async e => {
    e.preventDefault();
    const boton = $('button[type=submit]', form), error = $('.error-modal', form);
    boton.disabled = true; error.hidden = true;
    try {
      await onGuardar(Object.fromEntries(new FormData(form)));
      dlg.close();
    } catch (err) {
      error.textContent = err.message; error.hidden = false;
    } finally {
      boton.disabled = false;
    }
  };
  dlg.showModal();
  if (alAbrir) alAbrir(form);
}
