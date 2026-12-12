// Vistas de la aplicación. Cada vista pide datos a la API y dibuja el HTML.
const contenido = $('#contenido');

const vistas = {
  dashboard: vistaDashboard, clientes: vistaClientes, planes: vistaPlanes,
  contratos: vistaContratos, facturas: vistaFacturas, pagos: vistaPagos
};

async function navegar() {
  const nombre = location.hash.replace('#/', '') || 'dashboard';
  const vista = vistas[nombre] ? nombre : 'dashboard';
  $$('#menu a').forEach(a => a.classList.toggle('activo', a.dataset.vista === vista));
  contenido.innerHTML = '<p class="cargando">Cargando…</p>';
  try {
    await vistas[vista]();
  } catch (e) {
    contenido.innerHTML = `<div class="vacio error">${esc(e.message)}</div>`;
  }
}
window.addEventListener('hashchange', navegar);
navegar();

/* ===================== DASHBOARD ===================== */
async function vistaDashboard() {
  const d = await Api.get('/dashboard');
  const tarjeta = (icono, titulo, valor, clase = '') =>
    `<div class="tarjeta ${clase}"><span class="tarjeta-icono">${icono}</span><div><p>${esc(titulo)}</p><strong>${valor}</strong></div></div>`;
  contenido.innerHTML = encabezado('Dashboard', 'Resumen general del negocio') + `<div class="tarjetas">
    ${tarjeta('👥', 'Clientes activos', d.clientesActivos)}
    ${tarjeta('📝', 'Contratos activos', d.contratosActivos)}
    ${tarjeta('🧾', 'Facturas pendientes', d.facturasPendientes, 'azul')}
    ${tarjeta('⚠️', 'Facturas vencidas', d.facturasVencidas, 'rojo')}
    ${tarjeta('💰', 'Monto por cobrar', dinero(d.montoPorCobrar), 'naranja')}
    ${tarjeta('✅', 'Cobrado este mes', dinero(d.cobradoEsteMes), 'verde')}
  </div>`;
}

/* ===================== CLIENTES ===================== */
async function vistaClientes() {
  const clientes = await Api.get('/clientes');
  contenido.innerHTML = encabezado('Clientes', 'Personas con servicio de internet',
    '<input id="buscar" class="buscar" placeholder="Buscar cliente…"><button class="btn" id="nuevo">+ Nuevo cliente</button>') +
    tabla([
      { t: 'Nombre', f: c => `<strong>${esc(c.nombreCompleto)}</strong>` },
      { t: 'Cédula', f: c => esc(c.cedula) },
      { t: 'Teléfono', f: c => esc(c.telefono) },
      { t: 'Correo', f: c => esc(c.email) },
      { t: 'Dirección', f: c => esc(c.direccion) },
      { t: 'Estado', f: c => insignia(c.estado) },
      { t: '', cls: 'der', f: c => `<button class="btn mini sec" data-editar="${c.id}">Editar</button>
                                    <button class="btn mini peligro" data-borrar="${c.id}">Desactivar</button>` }
    ], clientes, 'Aún no hay clientes registrados.');
  activarFiltros();
  $('#nuevo').onclick = () => formCliente();
  $$('[data-editar]').forEach(b => b.onclick = () => formCliente(clientes.find(c => c.id == b.dataset.editar)));
  $$('[data-borrar]').forEach(b => b.onclick = () => {
    if (confirm('¿Desactivar este cliente?'))
      ejecutar(() => Api.del('/clientes/' + b.dataset.borrar), 'Cliente desactivado', vistaClientes);
  });
}

function formCliente(c) {
  abrirModal({
    titulo: c ? 'Editar cliente' : 'Nuevo cliente',
    html: `<div class="grid2">${campo('Nombre', 'nombre', c?.nombre)}${campo('Apellido', 'apellido', c?.apellido)}</div>
           ${campo('Cédula (11 dígitos)', 'cedula', c?.cedula)}
           ${campo('Dirección', 'direccion', c?.direccion)}
           <div class="grid2">${campo('Teléfono', 'telefono', c?.telefono, { requerido: false })}
           ${campo('Correo electrónico', 'email', c?.email, { type: 'email', requerido: false })}</div>`,
    onGuardar: async datos => {
      await (c ? Api.put('/clientes/' + c.id, datos) : Api.post('/clientes', datos));
      aviso(c ? 'Cliente actualizado' : 'Cliente creado');
      vistaClientes();
    }
  });
}

/* ===================== PLANES ===================== */
async function vistaPlanes() {
  const planes = await Api.get('/planes');
  contenido.innerHTML = encabezado('Planes de internet', 'Residenciales y empresariales',
    '<button class="btn" id="nuevo">+ Nuevo plan</button>') +
    tabla([
      { t: 'Plan', f: p => `<strong>${esc(p.nombre)}</strong>` },
      { t: 'Tipo', f: p => insignia(p.tipo) },
      { t: 'Velocidad', f: p => `${p.velocidadMbps} Mbps` },
      { t: 'Precio base', cls: 'der', f: p => dinero(p.precioBase) },
      { t: 'Extras', f: p => p.tipo === 'Empresarial' ? `IP fija ${dinero(p.cargoIpFija)} · SLA ${p.slaHoras} h` : '—' },
      { t: 'Mensual (con ITBIS)', cls: 'der', f: p => `<strong>${dinero(p.precioMensual)}</strong>` },
      { t: '', cls: 'der', f: p => `<button class="btn mini sec" data-editar="${p.id}">Editar</button>
                                    <button class="btn mini peligro" data-borrar="${p.id}">Desactivar</button>` }
    ], planes, 'Aún no hay planes registrados.');
  $('#nuevo').onclick = () => formPlan();
  $$('[data-editar]').forEach(b => b.onclick = () => formPlan(planes.find(p => p.id == b.dataset.editar)));
  $$('[data-borrar]').forEach(b => b.onclick = () => {
    if (confirm('¿Desactivar este plan?'))
      ejecutar(() => Api.del('/planes/' + b.dataset.borrar), 'Plan desactivado', vistaPlanes);
  });
}

function formPlan(p) {
  abrirModal({
    titulo: p ? 'Editar plan' : 'Nuevo plan',
    html: `${selector('Tipo de plan', 'tipo', [{ valor: 'Residencial', texto: 'Residencial' }, { valor: 'Empresarial', texto: 'Empresarial' }], p?.tipo, p ? 'disabled' : '')}
           ${campo('Nombre del plan', 'nombre', p?.nombre)}
           <div class="grid2">${campo('Velocidad (Mbps)', 'velocidadMbps', p?.velocidadMbps, { type: 'number', extra: 'min="1"' })}
           ${campo('Precio base (RD$)', 'precioBase', p?.precioBase, { type: 'number', extra: 'min="1" step="0.01"' })}</div>
           <div class="grid2 solo-empresarial" hidden>${campo('Cargo IP fija (RD$)', 'cargoIpFija', p?.cargoIpFija ?? 1500, { type: 'number', requerido: false, extra: 'min="0" step="0.01"' })}
           ${campo('SLA (horas)', 'slaHoras', p?.slaHoras ?? 4, { type: 'number', requerido: false, extra: 'min="1"' })}</div>`,
    alAbrir: form => {
      const sel = form.elements.tipo, extras = $('.solo-empresarial', form);
      const mostrar = () => extras.hidden = sel.value !== 'Empresarial' || !!p;
      sel.onchange = mostrar; mostrar();
    },
    onGuardar: async datos => {
      datos.tipo = p ? p.tipo : datos.tipo;
      datos.velocidadMbps = Number(datos.velocidadMbps);
      datos.precioBase = Number(datos.precioBase);
      datos.cargoIpFija = datos.cargoIpFija ? Number(datos.cargoIpFija) : null;
      datos.slaHoras = datos.slaHoras ? Number(datos.slaHoras) : null;
      await (p ? Api.put('/planes/' + p.id, datos) : Api.post('/planes', datos));
      aviso(p ? 'Plan actualizado' : 'Plan creado');
      vistaPlanes();
    }
  });
}

/* ===================== CONTRATOS ===================== */
async function vistaContratos() {
  const contratos = await Api.get('/contratos');
  contenido.innerHTML = encabezado('Contratos', 'Servicios contratados por los clientes',
    '<input id="buscar" class="buscar" placeholder="Buscar contrato…"><select id="filtro-estado" class="buscar"><option value="">Todos los estados</option><option>Activo</option><option>Suspendido</option><option>Cancelado</option></select><button class="btn" id="nuevo">+ Nuevo contrato</button>') +
    tabla([
      { t: '#', f: c => c.id },
      { t: 'Cliente', f: c => `<strong>${esc(c.cliente)}</strong>` },
      { t: 'Plan', f: c => esc(c.plan) },
      { t: 'Mensual', cls: 'der', f: c => dinero(c.precioMensual) },
      { t: 'Inicio', f: c => fecha(c.fechaInicio) },
      { t: 'Corte', f: c => 'Día ' + c.diaCorte },
      { t: 'Estado', f: c => insignia(c.estado) },
      { t: '', cls: 'der', f: c => c.estado === 'Cancelado' ? '' :
          (c.estado === 'Activo'
            ? `<button class="btn mini sec" data-estado="suspender" data-id="${c.id}">Suspender</button>`
            : `<button class="btn mini sec" data-estado="reactivar" data-id="${c.id}">Reactivar</button>`) +
          ` <button class="btn mini peligro" data-estado="cancelar" data-id="${c.id}">Cancelar</button>` }
    ], contratos, 'Aún no hay contratos.', c => `data-estado="${esc(c.estado)}"`);
  activarFiltros();
  $('#nuevo').onclick = formContrato;
  $$('button[data-estado]').forEach(b => b.onclick = () => {
    if (b.dataset.estado === 'cancelar' && !confirm('¿Cancelar este contrato? No se podrá reactivar.')) return;
    ejecutar(() => Api.put(`/contratos/${b.dataset.id}/${b.dataset.estado}`), 'Contrato actualizado', vistaContratos);
  });
}

async function formContrato() {
  const [clientes, planes] = await Promise.all([Api.get('/clientes'), Api.get('/planes')]);
  const hoy = new Date().toISOString().slice(0, 10);
  abrirModal({
    titulo: 'Nuevo contrato',
    html: `${selector('Cliente', 'clienteId', clientes.filter(c => c.estado === 'Activo').map(c => ({ valor: c.id, texto: `${c.nombreCompleto} (${c.cedula})` })))}
           ${selector('Plan', 'planId', planes.map(p => ({ valor: p.id, texto: `${p.nombre} · ${p.velocidadMbps} Mbps · ${dinero(p.precioMensual)}` })))}
           <div class="grid2">${campo('Fecha de inicio', 'fechaInicio', hoy, { type: 'date' })}
           ${campo('Día de corte (1-28)', 'diaCorte', 1, { type: 'number', extra: 'min="1" max="28"' })}</div>
           ${campo('Dirección de instalación', 'direccionInstalacion')}`,
    onGuardar: async d => {
      await Api.post('/contratos', {
        clienteId: Number(d.clienteId), planId: Number(d.planId), fechaInicio: d.fechaInicio,
        diaCorte: Number(d.diaCorte), direccionInstalacion: d.direccionInstalacion
      });
      aviso('Contrato creado');
      vistaContratos();
    }
  });
}

/* ===================== FACTURAS ===================== */
const MESES = ['Enero', 'Febrero', 'Marzo', 'Abril', 'Mayo', 'Junio', 'Julio', 'Agosto', 'Septiembre', 'Octubre', 'Noviembre', 'Diciembre'];

async function vistaFacturas() {
  const facturas = await Api.get('/facturas');
  contenido.innerHTML = encabezado('Facturas', 'Facturación mensual, mora y balances',
    '<input id="buscar" class="buscar" placeholder="Buscar factura…"><select id="filtro-estado" class="buscar"><option value="">Todos los estados</option><option>Pendiente</option><option>Parcial</option><option>Vencida</option><option>Pagada</option></select><button class="btn" id="generar">⚡ Generar facturas</button>') +
    tabla([
      { t: 'Número', f: f => `<strong>${esc(f.numero)}</strong>` },
      { t: 'Cliente', f: f => esc(f.cliente) },
      { t: 'Plan', f: f => esc(f.plan) },
      { t: 'Período', f: f => esc(f.periodo) },
      { t: 'Vence', f: f => fecha(f.fechaVencimiento) },
      { t: 'Mora', cls: 'der', f: f => f.mora > 0 ? dinero(f.mora) : '—' },
      { t: 'Total', cls: 'der', f: f => dinero(f.total) },
      { t: 'Balance', cls: 'der', f: f => `<strong>${dinero(f.balance)}</strong>` },
      { t: 'Estado', f: f => insignia(f.estado) },
      { t: '', cls: 'der', f: f => f.estado === 'Pagada' ? '' : `<button class="btn mini" data-pagar="${f.id}">Pagar</button>` }
    ], facturas, 'Aún no hay facturas. Use “Generar facturas” para crear las del mes.', f => `data-estado="${esc(f.estado)}"`);
  activarFiltros();
  $('#generar').onclick = formGenerar;
  $$('[data-pagar]').forEach(b => b.onclick = () => formPago(facturas.find(f => f.id == b.dataset.pagar)));
}

function formGenerar() {
  const hoy = new Date();
  abrirModal({
    titulo: 'Generar facturas del período',
    textoGuardar: 'Generar',
    html: `<p class="ayuda">Se crea una factura por cada contrato activo que aún no tenga factura en el período.</p>
           <div class="grid2">${selector('Mes', 'mes', MESES.map((m, i) => ({ valor: i + 1, texto: m })), hoy.getMonth() + 1)}
           ${campo('Año', 'anio', hoy.getFullYear(), { type: 'number', extra: 'min="2000" max="2100"' })}</div>`,
    onGuardar: async d => {
      const r = await Api.post(`/facturas/generar/${Number(d.anio)}/${Number(d.mes)}`);
      aviso(`${r.generadas} factura(s) generada(s), ${r.omitidas} omitida(s)`);
      vistaFacturas();
    }
  });
}

function formPago(f) {
  abrirModal({
    titulo: `Registrar pago · ${f.numero}`,
    textoGuardar: 'Registrar pago',
    html: `<p class="ayuda">${esc(f.cliente)} · Balance pendiente: <strong>${dinero(f.balance)}</strong></p>
           ${campo('Monto a pagar (RD$)', 'monto', f.balance.toFixed(2), { type: 'number', extra: `min="0.01" max="${f.balance.toFixed(2)}" step="0.01"` })}
           ${selector('Método de pago', 'metodo', [{ valor: 'Efectivo', texto: 'Efectivo' }, { valor: 'Tarjeta', texto: 'Tarjeta' }, { valor: 'Transferencia', texto: 'Transferencia' }])}
           <div class="m-tarjeta" hidden>${campo('Últimos 4 dígitos de la tarjeta', 'ultimosDigitos', '', { requerido: false, extra: 'maxlength="4"' })}</div>
           <div class="m-transferencia" hidden>${campo('Banco', 'banco', '', { requerido: false })}</div>
           <div class="m-ref" hidden>${campo('Número de referencia', 'referencia', '', { requerido: false })}</div>`,
    alAbrir: form => {
      const mostrar = () => {
        const m = form.elements.metodo.value;
        $('.m-tarjeta', form).hidden = m !== 'Tarjeta';
        $('.m-transferencia', form).hidden = m !== 'Transferencia';
        $('.m-ref', form).hidden = m === 'Tarjeta' ? true : false;
      };
      form.elements.metodo.onchange = mostrar; mostrar();
    },
    onGuardar: async d => {
      await Api.post('/pagos', {
        facturaId: f.id, monto: Number(d.monto), metodo: d.metodo,
        referencia: d.referencia || null, ultimosDigitos: d.ultimosDigitos || null, banco: d.banco || null
      });
      aviso('Pago registrado');
      vistaFacturas();
    }
  });
}

/* ===================== PAGOS ===================== */
async function vistaPagos() {
  const pagos = await Api.get('/pagos');
  contenido.innerHTML = encabezado('Pagos', 'Historial de pagos recibidos',
    '<input id="buscar" class="buscar" placeholder="Buscar pago…">') +
    tabla([
      { t: 'Fecha', f: p => fecha(p.fechaPago) },
      { t: 'Factura', f: p => `<strong>${esc(p.facturaNumero)}</strong>` },
      { t: 'Cliente', f: p => esc(p.cliente) },
      { t: 'Método', f: p => insignia(p.metodo) },
      { t: 'Referencia', f: p => esc(p.referencia) || '—' },
      { t: 'Monto', cls: 'der', f: p => dinero(p.monto) },
      { t: 'Comisión', cls: 'der', f: p => p.comision > 0 ? dinero(p.comision) : '—' },
      { t: 'Neto', cls: 'der', f: p => `<strong>${dinero(p.montoNeto)}</strong>` }
    ], pagos, 'Aún no se han registrado pagos.');
  activarFiltros();
}
