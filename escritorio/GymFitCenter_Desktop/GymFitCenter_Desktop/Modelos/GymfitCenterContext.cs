using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;

namespace GymFitCenter_Desktop.Modelos;

public partial class GymfitCenterContext : DbContext
{
    public GymfitCenterContext()
    {
    }

    public GymfitCenterContext(DbContextOptions<GymfitCenterContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Actividades> Actividades { get; set; }

    public virtual DbSet<AuditoriaEmpleados> AuditoriaEmpleados { get; set; }

    public virtual DbSet<Bizums> Bizums { get; set; }

    public virtual DbSet<BonosClientes> BonosClientes { get; set; }

    public virtual DbSet<Clientes> Clientes { get; set; }

    public virtual DbSet<Efectivos> Efectivos { get; set; }

    public virtual DbSet<Empleados> Empleados { get; set; }

    public virtual DbSet<Gimnasios> Gimnasios { get; set; }

    public virtual DbSet<Pagos> Pagos { get; set; }

    public virtual DbSet<Pedidos> Pedidos { get; set; }

    public virtual DbSet<PedidosProductos> PedidosProductos { get; set; }

    public virtual DbSet<Permisos> Permisos { get; set; }

    public virtual DbSet<Productos> Productos { get; set; }

    public virtual DbSet<Reservas> Reservas { get; set; }

    public virtual DbSet<Roles> Roles { get; set; }

    public virtual DbSet<Salas> Salas { get; set; }

    public virtual DbSet<Sesiones> Sesiones { get; set; }

    public virtual DbSet<Suscripciones> Suscripciones { get; set; }

    public virtual DbSet<TarifasActividades> TarifasActividades { get; set; }

    public virtual DbSet<Tarjetas> Tarjetas { get; set; }

    public virtual DbSet<TiposActividades> TiposActividades { get; set; }

    public virtual DbSet<TiposBonos> TiposBonos { get; set; }

    public virtual DbSet<TiposSuscripciones> TiposSuscripciones { get; set; }

    public virtual DbSet<Transferencias> Transferencias { get; set; }

    public virtual DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        optionsBuilder
            .UseLazyLoadingProxies()
            .UseMySQL(config.GetConnectionString("GymFit")!);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Actividades>(entity =>
        {
            entity.HasKey(e => e.IdActividad).HasName("PRIMARY");

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.TarifaActividadIdTarifaActividadNavigation).WithMany(p => p.Actividades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Actividad_Tarifa_Actividad1");

            entity.HasOne(d => d.TipoActividadIdTipoNavigation).WithMany(p => p.Actividades)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Actividad_Tipo_Actividad1");
        });

        modelBuilder.Entity<AuditoriaEmpleados>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("PRIMARY");

            entity.HasOne(d => d.EmpleadosIdUsuarioNavigation).WithMany(p => p.AuditoriaEmpleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Auditoria_Empleados_Empleados1");
        });

        modelBuilder.Entity<Bizums>(entity =>
        {
            entity.HasKey(e => e.PagosIdPago).HasName("PRIMARY");

            entity.HasOne(d => d.PagosIdPagoNavigation).WithOne(p => p.Bizums)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Bizums_Pagos1");
        });

        modelBuilder.Entity<BonosClientes>(entity =>
        {
            entity.HasKey(e => e.IdBono).HasName("PRIMARY");

            entity.HasOne(d => d.ClientesIdUsuarioNavigation).WithMany(p => p.BonosClientes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Bonos_Clientes_Clientes1");

            entity.HasOne(d => d.PagosIdPagoNavigation).WithMany(p => p.BonosClientes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Bonos_Clientes_Pagos1");

            entity.HasOne(d => d.TiposBonosIdTipoBonoNavigation).WithMany(p => p.BonosClientes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Bonos_Clientes_Tipos_Bonos1");
        });

        modelBuilder.Entity<Clientes>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Clientes)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Cliente_Usuario1");
        });

        modelBuilder.Entity<Efectivos>(entity =>
        {
            entity.HasKey(e => e.PagoIdPago).HasName("PRIMARY");

            entity.HasOne(d => d.PagoIdPagoNavigation).WithOne(p => p.Efectivos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Efectivo_Pago1");
        });

        modelBuilder.Entity<Empleados>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.HasOne(d => d.GimnasioIdGimnasioNavigation).WithMany(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Empleado_Gimnasio1");

            entity.HasOne(d => d.IdUsuarioNavigation).WithOne(p => p.Empleados)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Empleado_Usuario1");
        });

        modelBuilder.Entity<Gimnasios>(entity =>
        {
            entity.HasKey(e => e.IdGimnasio).HasName("PRIMARY");

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<Pagos>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PRIMARY");

            entity.HasOne(d => d.ClientesIdUsuarioNavigation).WithMany(p => p.Pagos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_pagos_clientes1");
        });

        modelBuilder.Entity<Pedidos>(entity =>
        {
            entity.HasKey(e => e.IdPedido).HasName("PRIMARY");

            entity.HasOne(d => d.ClientesIdUsuarioNavigation).WithMany(p => p.Pedidos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Pedidos_Clientes1");

            entity.HasOne(d => d.PagosIdPagoNavigation).WithMany(p => p.Pedidos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Pedidos_Pagos1");
        });

        modelBuilder.Entity<PedidosProductos>(entity =>
        {
            entity.HasKey(e => new { e.PedidoIdPedido, e.ProductoIdProducto }).HasName("PRIMARY");

            entity.HasOne(d => d.PedidoIdPedidoNavigation).WithMany(p => p.PedidosProductos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Pedido_has_Productos_Pedido1");

            entity.HasOne(d => d.ProductoIdProductoNavigation).WithMany(p => p.PedidosProductos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Pedido_has_Productos_Productos1");
        });

        modelBuilder.Entity<Permisos>(entity =>
        {
            entity.HasKey(e => e.IdPermiso).HasName("PRIMARY");
        });

        modelBuilder.Entity<Productos>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PRIMARY");
        });

        modelBuilder.Entity<Reservas>(entity =>
        {
            entity.HasKey(e => e.IdReserva).HasName("PRIMARY");

            entity.HasOne(d => d.BonosClientesIdBonoNavigation).WithMany(p => p.Reservas).HasConstraintName("fk_Reservas_Bonos_Clientes1");

            entity.HasOne(d => d.ClienteIdUsuarioNavigation).WithMany(p => p.Reservas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Reserva_Cliente1");

            entity.HasOne(d => d.PagosIdPagoNavigation).WithMany(p => p.Reservas).HasConstraintName("fk_Reservas_Pagos1");

            entity.HasOne(d => d.SesionIdSesionNavigation).WithMany(p => p.Reservas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Reserva_Sesion1");
        });

        modelBuilder.Entity<Roles>(entity =>
        {
            entity.HasKey(e => e.IdRol).HasName("PRIMARY");

            entity.HasMany(d => d.PermisoIdPermiso).WithMany(p => p.RolIdRol)
                .UsingEntity<Dictionary<string, object>>(
                    "RolesPermisos",
                    r => r.HasOne<Permisos>().WithMany()
                        .HasForeignKey("PermisoIdPermiso")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_Rol_has_Permisos_Permisos1"),
                    l => l.HasOne<Roles>().WithMany()
                        .HasForeignKey("RolIdRol")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("fk_Rol_has_Permisos_Rol1"),
                    j =>
                    {
                        j.HasKey("RolIdRol", "PermisoIdPermiso").HasName("PRIMARY");
                        j.ToTable("roles_permisos");
                        j.HasIndex(new[] { "PermisoIdPermiso" }, "fk_Rol_has_Permisos_Permisos1_idx");
                        j.HasIndex(new[] { "RolIdRol" }, "fk_Rol_has_Permisos_Rol1_idx");
                        j.IndexerProperty<int>("RolIdRol").HasColumnName("Rol_id_rol");
                        j.IndexerProperty<int>("PermisoIdPermiso").HasColumnName("Permiso_id_permiso");
                    });
        });

        modelBuilder.Entity<Salas>(entity =>
        {
            entity.HasKey(e => e.IdSala).HasName("PRIMARY");

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.GimnasioIdGimnasioNavigation).WithMany(p => p.Salas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Sala_Gimnasio1");
        });

        modelBuilder.Entity<Sesiones>(entity =>
        {
            entity.HasKey(e => e.IdSesion).HasName("PRIMARY");

            entity.HasOne(d => d.ActividadIdActividadNavigation).WithMany(p => p.Sesiones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Sesion_Actividad1");

            entity.HasOne(d => d.EmpleadoIdUsuarioNavigation).WithMany(p => p.Sesiones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Sesion_Empleado1");

            entity.HasOne(d => d.SalaIdSalaNavigation).WithMany(p => p.Sesiones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Sesion_Sala1");
        });

        modelBuilder.Entity<Suscripciones>(entity =>
        {
            entity.HasKey(e => e.IdSuscripcion).HasName("PRIMARY");

            entity.HasOne(d => d.ClienteIdUsuarioNavigation).WithMany(p => p.Suscripciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Suscripcion_Cliente1");

            entity.HasOne(d => d.PagosIdPagoNavigation).WithMany(p => p.Suscripciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Suscripciones_Pagos1");

            entity.HasOne(d => d.TipoSuscripcionIdTipoSuscripcionNavigation).WithMany(p => p.Suscripciones)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Suscripcion_Tipo_Suscripcion1");
        });

        modelBuilder.Entity<TarifasActividades>(entity =>
        {
            entity.HasKey(e => e.IdTarifaActividad).HasName("PRIMARY");
        });

        modelBuilder.Entity<Tarjetas>(entity =>
        {
            entity.HasKey(e => new { e.NumTarjeta, e.PagoIdPago }).HasName("PRIMARY");

            entity.HasOne(d => d.PagoIdPagoNavigation).WithMany(p => p.Tarjetas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Tarjeta_Pago1");
        });

        modelBuilder.Entity<TiposActividades>(entity =>
        {
            entity.HasKey(e => e.IdTipo).HasName("PRIMARY");
        });

        modelBuilder.Entity<TiposBonos>(entity =>
        {
            entity.HasKey(e => e.IdTipoBono).HasName("PRIMARY");

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<TiposSuscripciones>(entity =>
        {
            entity.HasKey(e => e.IdTipoSuscripcion).HasName("PRIMARY");

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");
        });

        modelBuilder.Entity<Transferencias>(entity =>
        {
            entity.HasKey(e => new { e.NumCuenta, e.PagoIdPago }).HasName("PRIMARY");

            entity.HasOne(d => d.PagoIdPagoNavigation).WithMany(p => p.Transferencias)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Transferencia_Pago1");
        });

        modelBuilder.Entity<Usuarios>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PRIMARY");

            entity.Property(e => e.Activo).HasDefaultValueSql("'1'");

            entity.HasOne(d => d.RolIdRolNavigation).WithMany(p => p.Usuarios)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_Usuario_Rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
