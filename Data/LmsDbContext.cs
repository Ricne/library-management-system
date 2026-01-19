using LMS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LMS.Data
{
    public class LmsDbContext : DbContext
    {
        public LmsDbContext(DbContextOptions<LmsDbContext> options) : base(options) { }

        public DbSet<NhaXuatBan> NhaXuatBan { get; set; }
        public DbSet<TacGia> TacGia { get; set; }
        public DbSet<ChuDe> ChuDe { get; set; }
        public DbSet<ViTri> ViTri { get; set; }
        public DbSet<Sach> Sach { get; set; }
        public DbSet<PhieuMuonSach> PhieuMuonSach { get; set; }
        public DbSet<CT_PMS> CT_PMS { get; set; }
        public DbSet<DocGia> DocGia { get; set; }
        public DbSet<AdminAccount> AdminAccount { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<NhaXuatBan>().ToTable("NhaXuatBan");
            modelBuilder.Entity<TacGia>().ToTable("TacGia");
            modelBuilder.Entity<ChuDe>().ToTable("ChuDe");
            modelBuilder.Entity<ViTri>().ToTable("ViTri");
            modelBuilder.Entity<Sach>().ToTable("Sach");
            modelBuilder.Entity<PhieuMuonSach>().ToTable("PhieuMuonSach");
            modelBuilder.Entity<CT_PMS>().ToTable("CT_PMS");
            modelBuilder.Entity<CT_PMS>().HasKey(x => new { x.SoPhieu, x.MaSach });

            modelBuilder.Entity<CT_PMS>()
                .HasKey(x => new { x.SoPhieu, x.MaSach });

            modelBuilder.Entity<CT_PMS>()
                .HasOne(x => x.PhieuMuonSach)
                .WithMany(p => p.ChiTiet)
                .HasForeignKey(x => x.SoPhieu)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CT_PMS>()
                .HasOne(x => x.Sach)
                .WithMany(s => s.ChiTietMuon)
                .HasForeignKey(x => x.MaSach)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sach>()
                .Property(x => x.SoLuong)
                .HasDefaultValue(0);

            modelBuilder.Entity<PhieuMuonSach>()
                .HasOne(p => p.DocGia)
                .WithMany(d => d.PhieuMuons)
                .HasForeignKey(p => p.CCCD)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AdminAccount>()
                .HasIndex(x => x.Username).IsUnique();

            modelBuilder.Entity<NhaXuatBan>().Property(x => x.TenNXB).HasMaxLength(100);
            modelBuilder.Entity<TacGia>().Property(x => x.TenTG).HasMaxLength(50);
            modelBuilder.Entity<ChuDe>().Property(x => x.TenChuDe).HasMaxLength(100);

            modelBuilder.Entity<Sach>().Property(x => x.TenSach).HasMaxLength(100);
            modelBuilder.Entity<Sach>().Property(x => x.MoTa).HasMaxLength(500);
            modelBuilder.Entity<Sach>().Property(x => x.HinhAnh).HasMaxLength(100);
            modelBuilder.Entity<Sach>().Property(x => x.NgonNgu).HasMaxLength(50);

            modelBuilder.Entity<PhieuMuonSach>().Property(x => x.CCCD).HasMaxLength(12);
            modelBuilder.Entity<PhieuMuonSach>().Property(x => x.TrangThai).HasMaxLength(50);
        }
    }
}