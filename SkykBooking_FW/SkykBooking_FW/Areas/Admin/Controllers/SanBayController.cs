using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using SkykBooking_FW.Models;
using System.Net;
namespace SkykBooking_FW.Areas.Admin.Controllers
{
    
    public class SanBayController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        // GET: Admin/SanBay
        public ActionResult Index()
        {
            var sanBays = db.SanBays.ToList();
            return View(sanBays);
        }

        // --- 2. CREATE (Thêm Mới) ---
        // GET: Admin/SanBay/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/SanBay/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SanBay sanBay)
        {
            if (ModelState.IsValid)
            {
                db.SanBays.Add(sanBay);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sanBay);
        }

        // --- 3. EDIT (Chỉnh Sửa) ---
        // GET: Admin/SanBay/Edit/HAN
        public ActionResult Edit(string id) 
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            SanBay sanBay = db.SanBays.Find(id); 
            if (sanBay == null) return HttpNotFound();
            return View(sanBay);
        }

        // POST: Admin/SanBay/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SanBay sanBay)
        {
            if (ModelState.IsValid)
            {
                db.Entry(sanBay).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(sanBay);
        }

        // --- 4. DETAILS (Chi Tiết) ---
        // GET: Admin/SanBay/Details/HAN
        public ActionResult Details(string id) 
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            SanBay sanBay = db.SanBays.Find(id);
            if (sanBay == null) return HttpNotFound();
            return View(sanBay);
        }

        // --- 5. DELETE (Xóa) ---
        // GET: Admin/SanBay/Delete/HAN (Xác nhận)
        public ActionResult Delete(string id) 
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            SanBay sanBay = db.SanBays.Find(id);
            if (sanBay == null) return HttpNotFound();
            return View(sanBay);
        }

        // POST: Admin/SanBay/Delete/HAN (Thực thi xóa)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id) 
        {
            SanBay sanBay = db.SanBays.Find(id);
            db.SanBays.Remove(sanBay);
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