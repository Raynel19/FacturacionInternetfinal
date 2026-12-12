using System.Net.Http.Json;
using FacturacionInternet_final.Models;

namespace FacturacionInternet_final.Services;

public class DatosService
{
    private readonly HttpClient _http;
    public bool ModoDemo { get; private set; }

    private static readonly Dictionary<string, object> _demo = new()
    {
        ["planes"] = new List<PlanInternet>
        {
            new() { Id = 1, Nombre = "Básico", VelocidadMbps = 20, PrecioMensual = 900 },
            new() { Id = 2, Nombre = "Hogar", VelocidadMbps = 100, PrecioMensual = 1500 },
            new() { Id = 3, Nombre = "Pro", VelocidadMbps = 300, PrecioMensual = 2800 }
        },
        ["clientes"] = new List<Cliente>
        {
            new() { Id = 1, Nombre = "María Pérez", Email = "maria@correo.com", Telefono = "809-555-0101", PlanInternetId = 2 },
            new() { Id = 2, Nombre = "Juan Rosario", Email = "juan@correo.com", Telefono = "829-555-0144", PlanInternetId = 1 }
        },
        ["facturas"] = new List<Factura>
        {
            new() { Id = 1, ClienteId = 1, Monto = 1500, FechaEmision = DateTime.Today.AddDays(-20), FechaVencimiento = DateTime.Today.AddDays(-5) },
            new() { Id = 2, ClienteId = 2, Monto = 900, FechaEmision = DateTime.Today.AddDays(-3), FechaVencimiento = DateTime.Today.AddDays(12) }
        },
        ["pagos"] = new List<Pago>()
    };

    public DatosService(HttpClient http) => _http = http;

    private static List<T> Demo<T>(string recurso) => (List<T>)_demo[recurso];
    private static int GetId<T>(T o) => (int)typeof(T).GetProperty("Id")!.GetValue(o)!;
    private static void SetId<T>(T o, int id) => typeof(T).GetProperty("Id")!.SetValue(o, id);

    public async Task<List<T>> Listar<T>(string recurso)
    {
        if (!ModoDemo)
        {
            try { return await _http.GetFromJsonAsync<List<T>>(recurso) ?? new(); }
            catch { ModoDemo = true; }
        }
        return Demo<T>(recurso);
    }

    public async Task Guardar<T>(string recurso, T obj)
    {
        int id = GetId(obj);
        if (!ModoDemo)
        {
            try
            {
                var r = id == 0
                    ? await _http.PostAsJsonAsync(recurso, obj)
                    : await _http.PutAsJsonAsync($"{recurso}/{id}", obj);
                r.EnsureSuccessStatusCode();
                return;
            }
            catch { ModoDemo = true; }
        }
        var lista = Demo<T>(recurso);
        if (id == 0)
        {
            SetId(obj, lista.Select(x => GetId(x)).DefaultIfEmpty(0).Max() + 1);
            lista.Add(obj);
        }
        else
        {
            var i = lista.FindIndex(x => GetId(x) == id);
            if (i >= 0) lista[i] = obj;
        }
    }

    public async Task Borrar<T>(string recurso, int id)
    {
        if (!ModoDemo)
        {
            try
            {
                var r = await _http.DeleteAsync($"{recurso}/{id}");
                r.EnsureSuccessStatusCode();
                return;
            }
            catch { ModoDemo = true; }
        }
        Demo<T>(recurso).RemoveAll(x => GetId(x) == id);
    }
}