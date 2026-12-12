using FacturacionInternet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FacturacionInternet.Infrastructure.Data.Configuraciones;

public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> b)
    {
        b.ToTable("Clientes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(80).IsRequired();
        b.Property(x => x.Apellido).HasMaxLength(80).IsRequired();
        b.Property(x => x.Cedula).HasMaxLength(11).IsRequired();
        b.Property(x => x.Telefono).HasMaxLength(20);
        b.Property(x => x.Email).HasMaxLength(120);
        b.Property(x => x.Direccion).HasMaxLength(200).IsRequired();
        b.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => x.Cedula).IsUnique();
        b.Ignore(x => x.NombreCompleto);
    }
}

/// <summary>Herencia TPH: una sola tabla "Planes" con la columna TipoPlan.</summary>
public class PlanConfiguration : IEntityTypeConfiguration<PlanInternet>
{
    public void Configure(EntityTypeBuilder<PlanInternet> b)
    {
        b.ToTable("Planes");
        b.HasKey(x => x.Id);
        b.Property(x => x.Nombre).HasMaxLength(80).IsRequired();
        b.Property(x => x.PrecioBase).HasPrecision(18, 2);
        b.HasDiscriminator<string>("TipoPlan")
            .HasValue<PlanResidencial>("Residencial")
            .HasValue<PlanEmpresarial>("Empresarial");
    }
}

public class PlanEmpresarialConfiguration : IEntityTypeConfiguration<PlanEmpresarial>
{
    public void Configure(EntityTypeBuilder<PlanEmpresarial> b)
    {
        b.Property(x => x.CargoIpFija).HasPrecision(18, 2);
    }
}

public class ContratoConfiguration : IEntityTypeConfiguration<Contrato>
{
    public void Configure(EntityTypeBuilder<Contrato> b)
    {
        b.ToTable("Contratos");
        b.HasKey(x => x.Id);
        b.Property(x => x.DireccionInstalacion).HasMaxLength(200).IsRequired();
        b.Property(x => x.FechaInicio).HasColumnType("date");
        b.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
        b.HasOne(x => x.Cliente).WithMany(c => c.Contratos)
            .HasForeignKey(x => x.ClienteId).OnDelete(DeleteBehavior.Restrict);
        b.HasOne(x => x.Plan).WithMany()
            .HasForeignKey(x => x.PlanId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class FacturaConfiguration : IEntityTypeConfiguration<Factura>
{
    public void Configure(EntityTypeBuilder<Factura> b)
    {
        b.ToTable("Facturas");
        b.HasKey(x => x.Id);
        b.Property(x => x.Numero).HasMaxLength(30).IsRequired();
        b.Property(x => x.FechaEmision).HasColumnType("date");
        b.Property(x => x.FechaVencimiento).HasColumnType("date");
        b.Property(x => x.Subtotal).HasPrecision(18, 2);
        b.Property(x => x.Itbis).HasPrecision(18, 2);
        b.Property(x => x.Mora).HasPrecision(18, 2);
        b.Property(x => x.MontoPagado).HasPrecision(18, 2);
        b.Property(x => x.Estado).HasConversion<string>().HasMaxLength(20);
        b.HasIndex(x => x.Numero).IsUnique();
        b.HasIndex(x => new { x.ContratoId, x.Anio, x.Mes }).IsUnique(); // una factura por contrato y mes
        b.HasOne(x => x.Contrato).WithMany(c => c.Facturas)
            .HasForeignKey(x => x.ContratoId).OnDelete(DeleteBehavior.Restrict);
        b.Ignore(x => x.Total);
        b.Ignore(x => x.Balance);
    }
}

/// <summary>Herencia TPH: una sola tabla "Pagos" con la columna TipoPago.</summary>
public class PagoConfiguration : IEntityTypeConfiguration<Pago>
{
    public void Configure(EntityTypeBuilder<Pago> b)
    {
        b.ToTable("Pagos");
        b.HasKey(x => x.Id);
        b.Property(x => x.Monto).HasPrecision(18, 2);
        b.Property(x => x.FechaPago).HasColumnType("date");
        b.Property(x => x.Referencia).HasMaxLength(60);
        b.HasDiscriminator<string>("TipoPago")
            .HasValue<PagoEfectivo>("Efectivo")
            .HasValue<PagoTarjeta>("Tarjeta")
            .HasValue<PagoTransferencia>("Transferencia");
        b.HasOne(x => x.Factura).WithMany(f => f.Pagos)
            .HasForeignKey(x => x.FacturaId).OnDelete(DeleteBehavior.Restrict);
        b.Ignore(x => x.Metodo);
        b.Ignore(x => x.MontoNeto);
    }
}

public class PagoTarjetaConfiguration : IEntityTypeConfiguration<PagoTarjeta>
{
    public void Configure(EntityTypeBuilder<PagoTarjeta> b) => b.Property(x => x.UltimosDigitos).HasMaxLength(4);
}

public class PagoTransferenciaConfiguration : IEntityTypeConfiguration<PagoTransferencia>
{
    public void Configure(EntityTypeBuilder<PagoTransferencia> b) => b.Property(x => x.Banco).HasMaxLength(60);
}
