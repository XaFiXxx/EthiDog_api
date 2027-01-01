using EthiDog.Api.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace EthiDog.Api.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<BreedGroup> BreedGroups => Set<BreedGroup>();
    public DbSet<BreedSection> BreedSections => Set<BreedSection>();
    public DbSet<DogBreed> DogBreeds => Set<DogBreed>();
    public DbSet<BreedCharacteristic> BreedCharacteristics => Set<BreedCharacteristic>();
    public DbSet<BreedImage> BreedImages => Set<BreedImage>();
    public DbSet<QuestionnaireQuestion> QuestionnaireQuestions => Set<QuestionnaireQuestion>();
    public DbSet<QuestionnaireOption> QuestionnaireOptions => Set<QuestionnaireOption>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        // Obligatoire : configure les tables d'Identity
        base.OnModelCreating(builder);

        // Groupes FCI
        builder.Entity<BreedGroup>(entity =>
        {
            entity.Property(g => g.Name).IsRequired().HasMaxLength(100);
            entity.Property(g => g.Slug).IsRequired().HasMaxLength(120);
            entity.Property(g => g.Description).HasMaxLength(1000);

            entity.HasIndex(g => g.Slug).IsUnique();
            entity.HasIndex(g => g.FciGroupNumber).IsUnique();

            entity.HasMany(g => g.Sections)
                .WithOne(s => s.BreedGroup)
                .HasForeignKey(s => s.BreedGroupId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Sections FCI
        builder.Entity<BreedSection>(entity =>
        {
            entity.Property(s => s.Name).IsRequired().HasMaxLength(150);
            entity.Property(s => s.Slug).IsRequired().HasMaxLength(170);
            entity.Property(s => s.Description).HasMaxLength(1000);

            // Unicité au sein d'un même groupe
            entity.HasIndex(s => new { s.BreedGroupId, s.FciSectionNumber }).IsUnique();
            entity.HasIndex(s => new { s.BreedGroupId, s.Slug }).IsUnique();

            entity.HasMany(s => s.DogBreeds)
                .WithOne(b => b.BreedSection)
                .HasForeignKey(b => b.BreedSectionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Races
        builder.Entity<DogBreed>(entity =>
        {
            // Champs courts
            entity.Property(b => b.Name).IsRequired().HasMaxLength(100);
            entity.Property(b => b.Slug).IsRequired().HasMaxLength(120);
            entity.Property(b => b.OriginCountry).HasMaxLength(100);
            entity.Property(b => b.CoatType).HasMaxLength(200);
            entity.Property(b => b.CoatColors).HasMaxLength(300);

            // Description obligatoire, sans limite (type text)
            entity.Property(b => b.Description).IsRequired();

            // Les autres textes longs (History, Temperament, etc.)
            // n'ont pas de limite : PostgreSQL les stocke en text.

            // Tailles et poids : jusqu'à 999,99
            entity.Property(b => b.MaleHeightMinCm).HasPrecision(5, 2);
            entity.Property(b => b.MaleHeightMaxCm).HasPrecision(5, 2);
            entity.Property(b => b.FemaleHeightMinCm).HasPrecision(5, 2);
            entity.Property(b => b.FemaleHeightMaxCm).HasPrecision(5, 2);
            entity.Property(b => b.MaleWeightMinKg).HasPrecision(5, 2);
            entity.Property(b => b.MaleWeightMaxKg).HasPrecision(5, 2);
            entity.Property(b => b.FemaleWeightMinKg).HasPrecision(5, 2);
            entity.Property(b => b.FemaleWeightMaxKg).HasPrecision(5, 2);

            // Budget : jusqu'à 99 999 999,99
            entity.Property(b => b.PurchasePriceMin).HasPrecision(10, 2);
            entity.Property(b => b.PurchasePriceMax).HasPrecision(10, 2);
            entity.Property(b => b.MonthlyCostMin).HasPrecision(10, 2);
            entity.Property(b => b.MonthlyCostMax).HasPrecision(10, 2);

            entity.HasIndex(b => b.Slug).IsUnique();

            // 1 race : 0 ou 1 fiche de caractéristiques
            entity.HasOne(b => b.Characteristics)
                .WithOne(c => c.DogBreed)
                .HasForeignKey<BreedCharacteristic>(c => c.DogBreedId)
                .OnDelete(DeleteBehavior.Cascade);

            // 1 race : plusieurs images
            entity.HasMany(b => b.Images)
                .WithOne(i => i.DogBreed)
                .HasForeignKey(i => i.DogBreedId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Images
        builder.Entity<BreedImage>(entity =>
        {
            entity.Property(i => i.FilePath).IsRequired().HasMaxLength(500);
            entity.Property(i => i.AltText).IsRequired().HasMaxLength(300);

            entity.HasIndex(i => i.FilePath).IsUnique();

            // Une seule image principale par race
            entity.HasIndex(i => i.DogBreedId)
                .IsUnique()
                .HasFilter("\"IsPrimary\" = TRUE");
        });

        // Questions du questionnaire
        builder.Entity<QuestionnaireQuestion>(entity =>
        {
            entity.Property(q => q.Code).IsRequired().HasMaxLength(100);
            entity.Property(q => q.Text).IsRequired().HasMaxLength(300);
            entity.Property(q => q.Description).HasMaxLength(1000);

            entity.HasIndex(q => q.Code).IsUnique();
            entity.HasIndex(q => q.DisplayOrder).IsUnique();

            entity.HasMany(q => q.Options)
                .WithOne(o => o.QuestionnaireQuestion)
                .HasForeignKey(o => o.QuestionnaireQuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Réponses du questionnaire
        builder.Entity<QuestionnaireOption>(entity =>
        {
            entity.Property(o => o.Code).IsRequired().HasMaxLength(100);
            entity.Property(o => o.Text).IsRequired().HasMaxLength(200);

            // Un code unique au sein d'une même question
            entity.HasIndex(o => new { o.QuestionnaireQuestionId, o.Code }).IsUnique();

            // Un ordre d'affichage unique au sein d'une même question
            entity.HasIndex(o => new { o.QuestionnaireQuestionId, o.DisplayOrder }).IsUnique();
        });
    }
}