using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using SkykBooking_FW.Models;

namespace SkykBooking_FW.Areas.Admin.Controllers
{
    public class ChuyenBayController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private void LoadDropdownData(ChuyenBay chuyenBay = null)
        {
            ViewBag.MaDoiTac = new SelectList(db.DoiTacs.ToList(), "MaDoiTac", "TenDoiTac", chuyenBay?.MaDoiTac);

            var sanBays = db.SanBays.ToList();
            ViewBag.MaSanBayDi = new SelectList(sanBays, "MaSanBay", "TenSanBay", chuyenBay?.MaSanBayDi);
            ViewBag.MaSanBayDen = new SelectList(sanBays, "MaSanBay", "TenSanBay", chuyenBay?.MaSanBayDen);
        }

        // --- 1. INDEX (Danh sách) ---
        public ActionResult Index()
        {
            var chuyenBays = db.ChuyenBays
                               .Include(c => c.DoiTac)
                               .Include(c => c.SanBayDi)
                               .Include(c => c.SanBayDen)
                               .ToList();
            return View(chuyenBays);
        }

        // --- 2. CREATE (Thêm Mới) ---
        public ActionResult Create()
        {
            LoadDropdownData();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(ChuyenBay chuyenBay)
        {
            if (ModelState.IsValid)
            {
                chuyenBay.SoGheTrong = chuyenBay.TongSoGhe;
                db.ChuyenBays.Add(chuyenBay);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadDropdownData(chuyenBay);
            return View(chuyenBay);
        }

        // --- 3. EDIT (Chỉnh Sửa) ---
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            ChuyenBay chuyenBay = db.ChuyenBays.Find(id);
            if (chuyenBay == null) return HttpNotFound();
            LoadDropdownData(chuyenBay);
            return View(chuyenBay);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(ChuyenBay chuyenBay)
        {
            if (ModelState.IsValid)
            {
                db.Entry(chuyenBay).State = EntityState.Modified;

                db.Entry(chuyenBay).Property(x => x.TongSoGhe).IsModified = false;
                db.Entry(chuyenBay).Property(x => x.SoGheTrong).IsModified = false;

                db.SaveChanges();
                return RedirectToAction("Index");
            }
            LoadDropdownData(chuyenBay);
            return View(chuyenBay);
        }

        // --- 4. DETAILS (Chi Tiết) ---
        // GET: Admin/ChuyenBay/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            ChuyenBay chuyenBay = db.ChuyenBays
                                   .Include(c => c.DoiTac)
                                   .Include(c => c.SanBayDi)
                                   .Include(c => c.SanBayDen)
                                   .SingleOrDefault(c => c.MaChuyenBay == id);

            if (chuyenBay == null) return HttpNotFound();
            return View(chuyenBay);
        }

        // --- 5. DELETE (Xóa) ---
        // GET: Admin/ChuyenBay/Delete/5 (Xác nhận)
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            ChuyenBay chuyenBay = db.ChuyenBays
                                   .Include(c => c.DoiTac)
                                   .Include(c => c.SanBayDi)
                                   .Include(c => c.SanBayDen)
                                   .SingleOrDefault(c => c.MaChuyenBay == id);

            if (chuyenBay == null) return HttpNotFound();
            return View(chuyenBay);
        }

        // POST: Admin/ChuyenBay/Delete/5 (Thực thi xóa)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            ChuyenBay chuyenBay = db.ChuyenBays.Find(id);
            if (chuyenBay == null) return HttpNotFound(); 

            db.ChuyenBays.Remove(chuyenBay);
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}