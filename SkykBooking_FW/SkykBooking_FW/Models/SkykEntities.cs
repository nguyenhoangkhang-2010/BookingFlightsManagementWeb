using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SkykBooking_FW.Models
{
    // Bảng Sân Bay
    [Table("SanBay")]
    public class SanBay
    {
        [Key]
        [StringLength(5)]
        public string MaSanBay { get; set; }

        [Required]
        [StringLength(100)]
        public string TenSanBay { get; set; }

        [Required]
        [StringLength(50)]
        public string ThanhPho { get; set; }

        [StringLength(50)]
        public string QuocGia { get; set; }

        public virtual ICollection<ChuyenBay> ChuyenBayDis { get; set; }
        public virtual ICollection<ChuyenBay> ChuyenBayDens { get; set; }
    }

    // Bảng Đối Tác
    [Table("DoiTac")]
    public class DoiTac
    {
        [Key]
        public int MaDoiTac { get; set; }

        [Required]
        [StringLength(100)]
        public string TenDoiTac { get; set; }

        [StringLength(250)]
        public string Logo { get; set; }

        public virtual ICollection<ChuyenBay> ChuyenBays { get; set; }
    }

    // Bảng Chuyến Bay
    [Table("ChuyenBay")]
    public class ChuyenBay
    {
        [Key]
        public int MaChuyenBay { get; set; }

        public int MaDoiTac { get; set; }
        [ForeignKey("MaDoiTac")]
        public virtual DoiTac DoiTac { get; set; }

        [Required]
        [StringLength(20)]
        public string MaSoChuyenBay { get; set; }

        [Required]
        [StringLength(5)]
        public string MaSanBayDi { get; set; }
        [ForeignKey("MaSanBayDi")]
        public virtual SanBay SanBayDi { get; set; }

        [Required]
        [StringLength(5)]
        public string MaSanBayDen { get; set; }
        [ForeignKey("MaSanBayDen")]
        public virtual SanBay SanBayDen { get; set; }

        public DateTime ThoiGianDi { get; set; }
        public DateTime ThoiGianDen { get; set; }

        public decimal GiaVe { get; set; }

        public int TongSoGhe { get; set; }
        public int SoGheTrong { get; set; }

        [StringLength(20)]
        public string TrangThai { get; set; } = "Active";
    }

    // Bảng Đặt Vé
    [Table("DatVe")]
    public class DatVe
    {
        [Key]
        public int MaDatVe { get; set; }

        [Required]
        [StringLength(50)]
        public string HangVeDaChon { get; set; } 

        [Required]
        public decimal GiaVeHang { get; set; }
        public string MaKhachHang { get; set; }
        [ForeignKey("MaKhachHang")]
        public virtual ApplicationUser KhachHang { get; set; }

        public int MaChuyenBay { get; set; }
        [ForeignKey("MaChuyenBay")]
        public virtual ChuyenBay ChuyenBay { get; set; }

        public DateTime NgayDat { get; set; } = DateTime.Now;

        public decimal? TongTien { get; set; }

        [StringLength(20)]
        public string TrangThai { get; set; } = "Pending";

        public virtual ICollection<HanhKhach> HanhKhachs { get; set; }
    }

    // Bảng Hành Khách
    [Table("HanhKhach")]
    public class HanhKhach
    {
        [Key]
        public int MaHanhKhach { get; set; }

        public int MaDatVe { get; set; }
        [ForeignKey("MaDatVe")]
        public virtual DatVe DatVe { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }
        public string SoGhe { get; set; }
    }
}