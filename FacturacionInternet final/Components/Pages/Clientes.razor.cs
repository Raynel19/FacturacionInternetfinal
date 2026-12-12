using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using FacturacionInternet_final.Models;
using FacturacionInternet_final.Services;

namespace FacturacionInternet_final.Components.Pages;

public partial class Clientes : ComponentBase
{
    [Inject] private DatosService Datos { get; set; } = default!;
    [Inject] private IJSRuntime JS { get; set; } = default!;

    private List<Cliente> clientes = new();
    private List<PlanInternet> planes = new();
    private Cliente? editando;

    protected override async Task OnInitializedAsync()
    {
        planes = await Datos.Listar<PlanInternet>("planes");
        await Cargar();
    }

    private async Task Cargar()
    {
        clientes = await Datos.Listar<Cliente>("clientes");
    }

    private string NombrePlan(int id)
    {
        return planes.FirstOrDefault(p => p.Id == id)?.Nombre ?? "—";
    }

    private void Nuevo()
    {
        editando = new Cliente { PlanInternetId = planes.FirstOrDefault()?.Id ?? 0 };
    }

    private void Editar(Cliente c)
    {
        editando = new Cliente
        {
            Id = c.Id,
            Nombre = c.Nombre,
            Email = c.Email,
            Telefono = c.Telefono,
            PlanInternetId = c.PlanInternetId
        };
    }

    private void Cancelar()
    {
        editando = null;
    }

    private async Task Guardar()
    {
        await Datos.Guardar("clientes", editando!);
        editando = null;
        await Cargar();
    }

    private async Task Eliminar(Cliente c)
    {
        bool ok = await JS.InvokeAsync<bool>("confirm", $"¿Eliminar a {c.Nombre}? Esta acción no se puede deshacer.");
        if (!ok) return;
        await Datos.Borrar<Cliente>("clientes", c.Id);
        await Cargar();
    }
}
