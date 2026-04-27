using ImtahanProgrami.Models;
using Microsoft.EntityFrameworkCore;

namespace ImtahanProgrami.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ders> Dersler => Set<Ders>();
    public DbSet<Sagird> Sagirdler => Set<Sagird>();
    public DbSet<Imtahan> Imtahanlar => Set<Imtahan>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Ders>(entity =>
        {
            entity.ToTable("Dersler");

            entity.HasKey(x => x.DersKodu);

            entity.Property(x => x.DersKodu)
                .HasColumnType("char(3)")
                .IsRequired();

            entity.Property(x => x.DersAdi)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Sinif)
                .HasColumnType("numeric(2,0)")
                .IsRequired();

            entity.Property(x => x.MuellimAdi)
                .HasMaxLength(20)
                .IsRequired();

            entity.Property(x => x.MuellimSoyadi)
                .HasMaxLength(20)
                .IsRequired();
        });

        modelBuilder.Entity<Sagird>(entity =>
        {
            entity.ToTable("Sagirdler");

            entity.HasKey(x => x.Nomre);

            entity.Property(x => x.Nomre)
                .HasColumnType("numeric(5,0)")
                .ValueGeneratedNever();

            entity.Property(x => x.Ad)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Soyad)
                .HasMaxLength(30)
                .IsRequired();

            entity.Property(x => x.Sinif)
                .HasColumnType("numeric(2,0)")
                .IsRequired();
        });

        modelBuilder.Entity<Imtahan>(entity =>
        {
            entity.ToTable("Imtahanlar");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.DersKodu)
                .HasColumnType("char(3)")
                .IsRequired();

            entity.Property(x => x.SagirdNomresi)
                .HasColumnType("numeric(5,0)")
                .IsRequired();

            entity.Property(x => x.ImtahanTarixi)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(x => x.Qiymet)
                .HasColumnType("numeric(1,0)")
                .IsRequired();

            entity.HasOne(x => x.Ders)
                .WithMany(x => x.Imtahanlar)
                .HasForeignKey(x => x.DersKodu)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(x => x.Sagird)
                .WithMany(x => x.Imtahanlar)
                .HasForeignKey(x => x.SagirdNomresi)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}