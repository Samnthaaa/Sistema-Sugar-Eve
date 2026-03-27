using Microsoft.EntityFrameworkCore;
using SugarEveSystem.Models;

namespace SugarEveSystem.Data
{
    public class SugarEveContext : DbContext
    {
        public SugarEveContext(DbContextOptions<SugarEveContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<InventarioItem> InventarioItems { get; set; }
        public DbSet<Servicio> Servicios { get; set; }
        public DbSet<Checklist> Checklists { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Cotizacion> Cotizaciones { get; set; }
        public DbSet<DetalleCotizacion> DetallesCotizacion { get; set; }
        public DbSet<InventarioGlobo> InventarioGlobos { get; set; }
        public DbSet<InventarioBase> InventarioBases { get; set; }
        public DbSet<InventarioFlor> InventarioFlores { get; set; }
        public DbSet<InventarioMobiliario> InventarioMobiliarios { get; set; }
        public DbSet<InventarioInsumo> InventarioInsumos { get; set; }
        public DbSet<CotizacionChecklist> CotizacionChecklists { get; set; }
        public DbSet<ChecklistHistorial> ChecklistHistoriales { get; set; }
        public DbSet<NotificacionLeida> NotificacionesLeidas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ChecklistHistorial>()
                .HasOne(ch => ch.Cotizacion)
                .WithMany()
                .HasForeignKey(ch => ch.CotizacionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ChecklistHistorial>()
                .HasOne(ch => ch.Servicio)
                .WithMany()
                .HasForeignKey(ch => ch.ServicioId)
                .OnDelete(DeleteBehavior.SetNull);

            // Configuraciones Adicionales si se requieren (e.g. cascada)
            modelBuilder.Entity<Checklist>()
                .HasOne(c => c.Servicio)
                .WithMany(s => s.Checklists)
                .HasForeignKey(c => c.ServicioId)
                .OnDelete(DeleteBehavior.SetNull);



            modelBuilder.Entity<DetalleCotizacion>()
                .HasOne(d => d.Cotizacion)
                .WithMany(c => c.Detalles)
                .HasForeignKey(d => d.CotizacionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CotizacionChecklist>()
                .HasOne(cc => cc.Cotizacion)
                .WithMany()
                .HasForeignKey(cc => cc.CotizacionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<CotizacionChecklist>()
                .HasOne(cc => cc.Checklist)
                .WithMany()
                .HasForeignKey(cc => cc.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
