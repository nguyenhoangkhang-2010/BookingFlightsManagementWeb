using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using SkykBooking_FW.Models;
using System.Net;
namespace SkykBooking_FW.Controllers
{
    public class BookingController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index()
        {
            
            var featuredRoutes = db.ChuyenBays
                .Include(c => c.SanBayDi)
                .Include(c => c.SanBayDen)
                .Where(c => c.TrangThai == "Active" && c.ThoiGianDi > DateTime.Now)
                .GroupBy(c => new {
                    FromCode = c.SanBayDi.MaSanBay,
                    ToCode = c.SanBayDen.MaSanBay,
                    FromCity = c.SanBayDi.ThanhPho,
                    ToCity = c.SanBayDen.ThanhPho
                })
                .Select(g => g.FirstOrDefault()) 
                .Take(6) 
                .ToList();

            return View(featuredRoutes);
        }
        // GET: Booking/Search
        public ActionResult Search(string fromCity, string toCity, DateTime? departDate)
        {
            var query = db.ChuyenBays
                .Include(c => c.SanBayDi)
                .Include(c => c.SanBayDen)
                .Include(c => c.DoiTac)
                .AsQueryable();

            if (!string.IsNullOrEmpty(fromCity))
            {
                query = query.Where(c => c.SanBayDi.ThanhPho.Contains(fromCity) || c.SanBayDi.TenSanBay.Contains(fromCity));
            }

            if (!string.IsNullOrEmpty(toCity))
            {
                query = query.Where(c => c.SanBayDen.ThanhPho.Contains(toCity) || c.SanBayDen.TenSanBay.Contains(toCity));
            }

            if (departDate.HasValue)
            {
                DateTime startOfDay = departDate.Value.Date;
                DateTime endOfDay = startOfDay.AddDays(1);

                query = query.Where(c => c.ThoiGianDi >= startOfDay && c.ThoiGianDi < endOfDay);
            }

            var result = query.OrderBy(c => c.ThoiGianDi).ToList();

            ViewBag.FromCity = fromCity;
            ViewBag.ToCity = toCity;
            ViewBag.DepartDate = departDate?.ToString("yyyy-MM-dd");

            return View(result);
        }
        public ActionResult Checkout(int? flightId, string fareName) 
        {
            if (flightId == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest, "Không có ID chuyến bay được chọn.");
            }

            var flight = db.ChuyenBays
                .Include(c => c.DoiTac)
                .Include(c => c.SanBayDi)
                .Include(c => c.SanBayDen)
                .SingleOrDefault(c => c.MaChuyenBay == flightId);

            if (flight == null)
            {
                return HttpNotFound("Không tìm thấy chuyến bay này trong hệ thống.");
            }

            decimal priceMultiplier = 1.0M;
            if (fareName == "Deluxe") priceMultiplier = 1.4M;
            else if (fareName == "SkyBoss") priceMultiplier = 2.9M;

            decimal finalPrice = flight.GiaVe * priceMultiplier;

            ViewBag.FareName = fareName; 
            ViewBag.Subtotal = finalPrice;
            ViewBag.Discount = finalPrice * 0.10M; 
            ViewBag.Total = finalPrice - ViewBag.Discount;

            return View(flight);
        }
        
    }
}