using Microsoft.EntityFrameworkCore;

namespace Youssef_Hayani_Mounir.Entities;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<TypeChambre> TypesChambre => Set<TypeChambre>();

    public DbSet<Chambre> Chambres => Set<Chambre>();

    public DbSet<Client> Clients => Set<Client>();

    public DbSet<Reservation> Reservations => Set<Reservation>();

    public DbSet<Paiement> Paiements => Set<Paiement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Chambre>()
            .HasOne(chambre => chambre.TypeChambre)
            .WithMany(typeChambre => typeChambre.Chambres)
            .HasForeignKey(chambre => chambre.TypeChambreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Chambre>()
            .HasIndex(chambre => chambre.Numero)
            .IsUnique();

        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Chambre)
            .WithMany(chambre => chambre.Reservations)
            .HasForeignKey(reservation => reservation.ChambreId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Client)
            .WithMany(client => client.Reservations)
            .HasForeignKey(reservation => reservation.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Reservation>()
            .Property(reservation => reservation.Statut)
            .HasConversion<string>()
            .HasMaxLength(20);

        modelBuilder.Entity<Reservation>()
            .HasOne(reservation => reservation.Paiement)
            .WithOne(paiement => paiement.Reservation)
            .HasForeignKey<Paiement>(paiement => paiement.ReservationId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
