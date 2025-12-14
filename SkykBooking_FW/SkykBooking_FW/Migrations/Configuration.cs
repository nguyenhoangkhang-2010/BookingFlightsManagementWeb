namespace SkykBooking_FW.Migrations
{
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<SkykBooking_FW.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(SkykBooking_FW.Models.ApplicationDbContext context)
        {
            // 1. Thêm Sân Bay
            context.SanBays.AddOrUpdate(s => s.MaSanBay,
                new Models.SanBay { MaSanBay = "SGN", TenSanBay = "Tân Sơn Nhất", ThanhPho = "Hồ Chí Minh" },
                new Models.SanBay { MaSanBay = "HAN", TenSanBay = "Nội Bài", ThanhPho = "Hà Nội" },
                new Models.SanBay { MaSanBay = "DAD", TenSanBay = "Đà Nẵng", ThanhPho = "Đà Nẵng" },
                new Models.SanBay { MaSanBay = "PQC", TenSanBay = "Phú Quốc", ThanhPho = "Phú Quốc" }
            );

            // 2. Thêm Đối Tác (Hãng bay)
            context.DoiTacs.AddOrUpdate(d => d.TenDoiTac,
                new Models.DoiTac { TenDoiTac = "Vietnam Airlines", Logo = "vna.png" },
                new Models.DoiTac { TenDoiTac = "VietJet Air", Logo = "vj.png" },
                new Models.DoiTac { TenDoiTac = "Bamboo Airways", Logo = "bb.png" }
            );

            context.SaveChanges();
            var today = DateTime.Now.Date;

            context.ChuyenBays.AddOrUpdate(c => c.MaSoChuyenBay,
                // Chuyến HCM -> Đà Nẵng (Hôm nay)
                new Models.ChuyenBay
                {
                    MaSoChuyenBay = "VN123",
                    MaDoiTac = context.DoiTacs.FirstOrDefault(d => d.TenDoiTac == "Vietnam Airlines").MaDoiTac,
                    MaSanBayDi = "SGN",
                    MaSanBayDen = "DAD",
                    ThoiGianDi = today.AddHours(8),
                    ThoiGianDen = today.AddHours(9).AddMinutes(30),
                    GiaVe = 1500000,
                    TongSoGhe = 200,
                    SoGheTrong = 150
                },
                // Chuyến HCM -> Đà Nẵng (Ngày mai)
                new Models.ChuyenBay
                {
                    MaSoChuyenBay = "VJ456",
                    MaDoiTac = context.DoiTacs.FirstOrDefault(d => d.TenDoiTac == "VietJet Air").MaDoiTac,
                    MaSanBayDi = "SGN",
                    MaSanBayDen = "DAD",
                    ThoiGianDi = today.AddDays(1).AddHours(14),
                    ThoiGianDen = today.AddDays(1).AddHours(15).AddMinutes(30),
                    GiaVe = 850000,
                    TongSoGhe = 180,
                    SoGheTrong = 100
                },
                // Chuyến Hà Nội -> HCM
                new Models.ChuyenBay
                {
                    MaSoChuyenBay = "QH789",
                    MaDoiTac = context.DoiTacs.FirstOrDefault(d => d.TenDoiTac == "Bamboo Airways").MaDoiTac,
                    MaSanBayDi = "HAN",
                    MaSanBayDen = "SGN",
                    ThoiGianDi = today.AddHours(10),
                    ThoiGianDen = today.AddHours(12),
                    GiaVe = 2100000,
                    TongSoGhe = 160,
                    SoGheTrong = 20
                }
                );
        }
    }
}
