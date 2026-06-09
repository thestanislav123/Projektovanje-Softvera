using Microsoft.EntityFrameworkCore;
using StocarskoGazdinstvo.Models;

namespace StocarskoGazdinstvo.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User>                    Users          { get; set; }
        public DbSet<Kosnica>                 Kosnice        { get; set; }
        public DbSet<Proizvodnja>             Proizvodnja    { get; set; }
        public DbSet<Selidba>                 Selidbe        { get; set; }
        public DbSet<Proizvod>                Proizvodi      { get; set; }
        public DbSet<ZaliheProizvoda>         Zalihe         { get; set; }
        public DbSet<ZahtevZaDopunu>          Zahtevi        { get; set; }
        public DbSet<Isporuka>                Isporuke       { get; set; }
        public DbSet<Vozilo>                  Vozila         { get; set; }
        public DbSet<FinansijskaTransakcija>  Finansije      { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            var dbPath = System.IO.Path.Combine(
                System.AppDomain.CurrentDomain.BaseDirectory,
                "gazdinstvo.db"
            );
            options.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            foreach (var entity in modelBuilder.Model.GetEntityTypes())
                foreach (var prop in entity.GetProperties())
                    if (prop.ClrType == typeof(string))
                        prop.IsNullable = true;

            modelBuilder.Entity<User>().Property(u => u.Role).HasConversion<string>();
            modelBuilder.Entity<Kosnica>().Property(k => k.Status).HasConversion<string>();
            modelBuilder.Entity<Proizvod>().Property(p => p.Status).HasConversion<string>();
            modelBuilder.Entity<ZahtevZaDopunu>().Property(z => z.Status).HasConversion<string>();
            modelBuilder.Entity<Isporuka>().Property(i => i.Status).HasConversion<string>();
            modelBuilder.Entity<Vozilo>().Property(v => v.Status).HasConversion<string>();
            modelBuilder.Entity<FinansijskaTransakcija>().Property(f => f.Vrsta).HasConversion<string>();

            modelBuilder.Entity<FinansijskaTransakcija>()
                .Property(f => f.Iznos).HasColumnType("decimal(18,2)");
            modelBuilder.Entity<ZaliheProizvoda>()
                .Property(z => z.CenaPoJedinici).HasColumnType("decimal(18,2)");
        }
    }
}
