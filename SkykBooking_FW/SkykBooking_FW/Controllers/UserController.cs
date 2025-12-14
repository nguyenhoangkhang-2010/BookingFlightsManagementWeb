using Microsoft.AspNet.Identity;
using SkykBooking_FW.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;

namespace SkykBooking_FW.Controllers
{
    public class UserController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult MyBookings()
        {
            var userId = User.Identity.GetUserId();

            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);

            var list = db.DatVes
                .Include(d => d.ChuyenBay)
                .Include(d => d.ChuyenBay.SanBayDi)
                .Include(d => d.ChuyenBay.SanBayDen)
                .Where(d => d.MaKhachHang == userId
                         && d.TrangThai == "Đã thanh toán"
                         && d.NgayDat >= today && d.NgayDat < tomorrow)
                .OrderByDescending(d => d.NgayDat)
                .Select(d => new BookingDisplayVM
                {
                    MaDatVe = d.MaDatVe,
                    MaSoChuyenBay = d.ChuyenBay.MaSoChuyenBay,
                    TenSanBayDi = d.ChuyenBay.SanBayDi.ThanhPho,
                    TenSanBayDen = d.ChuyenBay.SanBayDen.ThanhPho,
                    ThoiGianDi = d.ChuyenBay.ThoiGianDi,
                    NgayDat = d.NgayDat,
                    TongTien = d.TongTien ?? 0,
                    TrangThai = d.TrangThai
                }).ToList();

            return View(list);
        }
        public ActionResult History(string filterType, DateTime? customDate)
        {
            var userId = User.Identity.GetUserId();

            DateTime fromDate = DateTime.Today.AddDays(-90);
            ViewBag.CurrentFilter = filterType ?? "90days";
            if (filterType == "9months") fromDate = DateTime.Today.AddMonths(-9);
            else if (filterType == "1year") fromDate = DateTime.Today.AddYears(-1);
            else if (filterType == "custom" && customDate.HasValue) fromDate = customDate.Value;

            var list = db.DatVes
                .Include(d => d.ChuyenBay)
                .Include(d => d.ChuyenBay.SanBayDi)
                .Include(d => d.ChuyenBay.SanBayDen)
                .Where(d => d.MaKhachHang == userId
                         && d.TrangThai == "Đã thanh toán"
                         && d.NgayDat >= fromDate)
                .OrderByDescending(d => d.NgayDat)
                .Select(d => new BookingDisplayVM
                {
                    MaDatVe = d.MaDatVe,
                    MaSoChuyenBay = d.ChuyenBay.MaSoChuyenBay,
                    TenSanBayDi = d.ChuyenBay.SanBayDi.ThanhPho,
                    TenSanBayDen = d.ChuyenBay.SanBayDen.ThanhPho,
                    ThoiGianDi = d.ChuyenBay.ThoiGianDi,
                    NgayDat = d.NgayDat,
                    TongTien = d.TongTien ?? 0,
                    TrangThai = d.TrangThai
                }).ToList();

            return View(list);
        }
    }
}