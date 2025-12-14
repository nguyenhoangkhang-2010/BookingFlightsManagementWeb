using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace SkykBooking_FW.Models
{
    public class BookingDisplayVM
    {
        public int MaDatVe { get; set; }
        public string MaSoChuyenBay { get; set; }
        public string TenSanBayDi { get; set; }
        public string TenSanBayDen { get; set; }
        public DateTime ThoiGianDi { get; set; }
        public DateTime NgayDat { get; set; }
        public decimal TongTien { get; set; }
        public string TrangThai { get; set; }
    }
}