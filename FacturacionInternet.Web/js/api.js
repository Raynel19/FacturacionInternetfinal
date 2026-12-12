// Capa de acceso a la API: todas las llamadas HTTP pasan por aquí.
const Api = (() => {
  async function solicitar(metodo, ruta, cuerpo) {
    let res;
    try {
      res = await fetch(API_URL + ruta, {
        method: metodo,
        headers: cuerpo ? { 'Content-Type': 'application/json' } : {},
        body: cuerpo ? JSON.stringify(cuerpo) : undefined
      });
    } catch {
      throw new Error('No se pudo conectar con la API. Verifique que esté en ejecución en ' + API_URL);
    }
    if (res.status === 204) return null;
    const datos = await res.json().catch(() => null);
    if (!res.ok) throw new Error((datos && datos.mensaje) || 'Error del servidor (' + res.status + ')');
    return datos;
  }

  return {
    get: ruta => solicitar('GET', ruta),
    post: (ruta, cuerpo) => solicitar('POST', ruta, cuerpo ?? {}),
    put: (ruta, cuerpo) => solicitar('PUT', ruta, cuerpo ?? {}),
    del: ruta => solicitar('DELETE', ruta)
  };
})();
