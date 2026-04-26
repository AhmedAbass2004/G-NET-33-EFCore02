using ER_core_2.Models;
using Microsoft.EntityFrameworkCore;

namespace ER_core_2;

public class EventDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer(
            "Server=localhost;Database=EventHub;Trusted_Connection=True;TrustServerCertificate=True;"
        );
    }

    public DbSet<Organizer> Organizers { get; set; }
    public DbSet<Profile> Profiles { get; set; }
    public DbSet<Event> Events { get; set; }
    public DbSet<Attendee> Attendees { get; set; }
    public DbSet<HomeAddress> HomeAddresses { get; set; }
    public DbSet<Badge> Badges { get; set; }
    public DbSet<Register> Registers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<HomeAddress>().HasKey(h => h.AddressId);

        modelBuilder
            .Entity<Attendee>()
            .HasOne(a => a.HomeAddress)
            .WithOne(h => h.attendee)
            .HasForeignKey<Attendee>(a => a.AddressId);

        modelBuilder
            .Entity<Badge>()
            .Property(b => b.IssuedAt)
            .HasDefaultValueSql("GETDATE()")
            .ValueGeneratedOnAdd();

        modelBuilder.Entity<Register>(builder =>
        {
            builder.HasKey(r => new { r.AttendeeId, r.EventId });

            builder
                .Property(r => r.CompletedAt)
                .HasDefaultValueSql("GETDATE()")
                .ValueGeneratedOnAdd();
        });

        modelBuilder.Entity<Event>(builder =>
        {
            builder
                .Property<DateTime>("CreatedAt")
                .HasDefaultValueSql("GETDATE()")
                .ValueGeneratedOnAdd();

            builder
                .Property<DateTime>("LastModifiedAt")
                .HasDefaultValueSql("GETDATE()")
                .ValueGeneratedOnAddOrUpdate();
        });
    }
}
