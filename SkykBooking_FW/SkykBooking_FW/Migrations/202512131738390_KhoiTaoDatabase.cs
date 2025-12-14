namespace SkykBooking_FW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KhoiTaoDatabase : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.ChuyenBay",
                c => new
                    {
                        MaChuyenBay = c.Int(nullable: false, identity: true),
                        MaDoiTac = c.Int(nullable: false),
                        MaSoChuyenBay = c.String(nullable: false, maxLength: 20),
                        MaSanBayDi = c.String(nullable: false, maxLength: 5),
                        MaSanBayDen = c.String(nullable: false, maxLength: 5),
                        ThoiGianDi = c.DateTime(nullable: false),
                        ThoiGianDen = c.DateTime(nullable: false),
                        GiaVe = c.Decimal(nullable: false, precision: 18, scale: 2),
                        TongSoGhe = c.Int(nullable: false),
                        SoGheTrong = c.Int(nullable: false),
                        TrangThai = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.MaChuyenBay)
                .ForeignKey("dbo.DoiTac", t => t.MaDoiTac, cascadeDelete: true)
                .ForeignKey("dbo.SanBay", t => t.MaSanBayDen)
                .ForeignKey("dbo.SanBay", t => t.MaSanBayDi)
                .Index(t => t.MaDoiTac)
                .Index(t => t.MaSanBayDi)
                .Index(t => t.MaSanBayDen);
            
            CreateTable(
                "dbo.DoiTac",
                c => new
                    {
                        MaDoiTac = c.Int(nullable: false, identity: true),
                        TenDoiTac = c.String(nullable: false, maxLength: 100),
                        Logo = c.String(maxLength: 250),
                    })
                .PrimaryKey(t => t.MaDoiTac);
            
            CreateTable(
                "dbo.SanBay",
                c => new
                    {
                        MaSanBay = c.String(nullable: false, maxLength: 5),
                        TenSanBay = c.String(nullable: false, maxLength: 100),
                        ThanhPho = c.String(nullable: false, maxLength: 50),
                        QuocGia = c.String(maxLength: 50),
                    })
                .PrimaryKey(t => t.MaSanBay);
            
            CreateTable(
                "dbo.DatVe",
                c => new
                    {
                        MaDatVe = c.Int(nullable: false, identity: true),
                        MaKhachHang = c.String(maxLength: 128),
                        MaChuyenBay = c.Int(nullable: false),
                        NgayDat = c.DateTime(nullable: false),
                        TongTien = c.Decimal(precision: 18, scale: 2),
                        TrangThai = c.String(maxLength: 20),
                    })
                .PrimaryKey(t => t.MaDatVe)
                .ForeignKey("dbo.ChuyenBay", t => t.MaChuyenBay, cascadeDelete: true)
                .ForeignKey("dbo.AspNetUsers", t => t.MaKhachHang)
                .Index(t => t.MaKhachHang)
                .Index(t => t.MaChuyenBay);
            
            CreateTable(
                "dbo.HanhKhach",
                c => new
                    {
                        MaHanhKhach = c.Int(nullable: false, identity: true),
                        MaDatVe = c.Int(nullable: false),
                        HoTen = c.String(nullable: false, maxLength: 100),
                        SoGhe = c.String(),
                    })
                .PrimaryKey(t => t.MaHanhKhach)
                .ForeignKey("dbo.DatVe", t => t.MaDatVe, cascadeDelete: true)
                .Index(t => t.MaDatVe);
            
            CreateTable(
                "dbo.AspNetUsers",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        HoTen = c.String(),
                        Email = c.String(maxLength: 256),
                        EmailConfirmed = c.Boolean(nullable: false),
                        PasswordHash = c.String(),
                        SecurityStamp = c.String(),
                        PhoneNumber = c.String(),
                        PhoneNumberConfirmed = c.Boolean(nullable: false),
                        TwoFactorEnabled = c.Boolean(nullable: false),
                        LockoutEndDateUtc = c.DateTime(),
                        LockoutEnabled = c.Boolean(nullable: false),
                        AccessFailedCount = c.Int(nullable: false),
                        UserName = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.UserName, unique: true, name: "UserNameIndex");
            
            CreateTable(
                "dbo.AspNetUserClaims",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        UserId = c.String(nullable: false, maxLength: 128),
                        ClaimType = c.String(),
                        ClaimValue = c.String(),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserLogins",
                c => new
                    {
                        LoginProvider = c.String(nullable: false, maxLength: 128),
                        ProviderKey = c.String(nullable: false, maxLength: 128),
                        UserId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.LoginProvider, t.ProviderKey, t.UserId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .Index(t => t.UserId);
            
            CreateTable(
                "dbo.AspNetUserRoles",
                c => new
                    {
                        UserId = c.String(nullable: false, maxLength: 128),
                        RoleId = c.String(nullable: false, maxLength: 128),
                    })
                .PrimaryKey(t => new { t.UserId, t.RoleId })
                .ForeignKey("dbo.AspNetUsers", t => t.UserId, cascadeDelete: true)
                .ForeignKey("dbo.AspNetRoles", t => t.RoleId, cascadeDelete: true)
                .Index(t => t.UserId)
                .Index(t => t.RoleId);
            
            CreateTable(
                "dbo.AspNetRoles",
                c => new
                    {
                        Id = c.String(nullable: false, maxLength: 128),
                        Name = c.String(nullable: false, maxLength: 256),
                    })
                .PrimaryKey(t => t.Id)
                .Index(t => t.Name, unique: true, name: "RoleNameIndex");
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.AspNetUserRoles", "RoleId", "dbo.AspNetRoles");
            DropForeignKey("dbo.AspNetUserRoles", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserLogins", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.DatVe", "MaKhachHang", "dbo.AspNetUsers");
            DropForeignKey("dbo.AspNetUserClaims", "UserId", "dbo.AspNetUsers");
            DropForeignKey("dbo.HanhKhach", "MaDatVe", "dbo.DatVe");
            DropForeignKey("dbo.DatVe", "MaChuyenBay", "dbo.ChuyenBay");
            DropForeignKey("dbo.ChuyenBay", "MaSanBayDi", "dbo.SanBay");
            DropForeignKey("dbo.ChuyenBay", "MaSanBayDen", "dbo.SanBay");
            DropForeignKey("dbo.ChuyenBay", "MaDoiTac", "dbo.DoiTac");
            DropIndex("dbo.AspNetRoles", "RoleNameIndex");
            DropIndex("dbo.AspNetUserRoles", new[] { "RoleId" });
            DropIndex("dbo.AspNetUserRoles", new[] { "UserId" });
            DropIndex("dbo.AspNetUserLogins", new[] { "UserId" });
            DropIndex("dbo.AspNetUserClaims", new[] { "UserId" });
            DropIndex("dbo.AspNetUsers", "UserNameIndex");
            DropIndex("dbo.HanhKhach", new[] { "MaDatVe" });
            DropIndex("dbo.DatVe", new[] { "MaChuyenBay" });
            DropIndex("dbo.DatVe", new[] { "MaKhachHang" });
            DropIndex("dbo.ChuyenBay", new[] { "MaSanBayDen" });
            DropIndex("dbo.ChuyenBay", new[] { "MaSanBayDi" });
            DropIndex("dbo.ChuyenBay", new[] { "MaDoiTac" });
            DropTable("dbo.AspNetRoles");
            DropTable("dbo.AspNetUserRoles");
            DropTable("dbo.AspNetUserLogins");
            DropTable("dbo.AspNetUserClaims");
            DropTable("dbo.AspNetUsers");
            DropTable("dbo.HanhKhach");
            DropTable("dbo.DatVe");
            DropTable("dbo.SanBay");
            DropTable("dbo.DoiTac");
            DropTable("dbo.ChuyenBay");
        }
    }
}
