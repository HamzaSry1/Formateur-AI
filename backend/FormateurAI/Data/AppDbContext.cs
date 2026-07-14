using System.Text.Json;
using FormateurAI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace FormateurAI.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Categorie> Categories => Set<Categorie>();
    public DbSet<Formateur> Formateurs => Set<Formateur>();
    public DbSet<Formation> Formations => Set<Formation>();
    public DbSet<Session> Sessions => Set<Session>();
    public DbSet<AppUser> Users => Set<AppUser>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Store List<string> as a JSON column (SQLite-friendly).
        var jsonOptions = new JsonSerializerOptions();
        var listConverter = new ValueConverter<List<string>, string>(
            v => JsonSerializer.Serialize(v, jsonOptions),
            v => JsonSerializer.Deserialize<List<string>>(v, jsonOptions) ?? new List<string>());

        var listComparer = new ValueComparer<List<string>>(
            (a, b) => (a ?? new()).SequenceEqual(b ?? new()),
            v => v == null ? 0 : v.Aggregate(0, (acc, s) => HashCode.Combine(acc, s.GetHashCode())),
            v => v.ToList());

        modelBuilder.Entity<Formation>(e =>
        {
            e.Property(f => f.Objectives).HasConversion(listConverter, listComparer);
            e.Property(f => f.Technologies).HasConversion(listConverter, listComparer);
            e.Property(f => f.Prerequisites).HasConversion(listConverter, listComparer);

            e.HasOne(f => f.Categorie)
                .WithMany(c => c.Formations)
                .HasForeignKey(f => f.CategorieId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(f => f.Formateur)
                .WithMany(t => t.Formations)
                .HasForeignKey(f => f.FormateurId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Session>(e =>
        {
            e.HasOne(s => s.Formation)
                .WithMany(f => f.Sessions)
                .HasForeignKey(s => s.FormationId)
                .OnDelete(DeleteBehavior.Cascade);

            e.HasOne(s => s.Formateur)
                .WithMany(t => t.Sessions)
                .HasForeignKey(s => s.FormateurId)
                .OnDelete(DeleteBehavior.SetNull);

            // Many-to-many Session <-> AppUser (implicit join table).
            e.HasMany(s => s.Users)
                .WithMany(u => u.Sessions)
                .UsingEntity(j => j.ToTable("SessionUsers"));
        });
    }
}
