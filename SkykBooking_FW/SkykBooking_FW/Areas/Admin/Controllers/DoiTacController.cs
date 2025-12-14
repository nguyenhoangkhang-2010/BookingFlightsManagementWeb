using SkykBooking_FW.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace SkykBooking_FW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DoiTacController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/DoiTac/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(DoiTac doiTac)
        {
            if (ModelState.IsValid)
            {
                db.DoiTacs.Add(doiTac);

                try
                {
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi lưu dữ liệu. Vui lòng kiểm tra Mã Đối Tác hoặc cấu hình DB. Chi tiết: " + ex.Message);
                }
            }
            return View(doiTac);
        }

        public ActionResult Edit(int? id) 
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DoiTac doiTac = db.DoiTacs.Find(id); 
            if (doiTac == null)
            {
                return HttpNotFound();
            }
            return View(doiTac);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DoiTac doiTac)
        {

            if (ModelState.IsValid)
            {
                db.Entry(doiTac).State = EntityState.Modified;

                try
                {
                    db.SaveChanges();
                    return RedirectToAction("Index");
                }
                catch (System.Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi lưu dữ liệu. Vui lòng kiểm tra lại. Chi tiết: " + ex.Message);
                }
            }
            return View(doiTac);
        }

        // GET: Admin/DoiTac/Details/5
        public ActionResult Details(int? id) 
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DoiTac doiTac = db.DoiTacs.Find(id); 
            if (doiTac == null)
            {
                return HttpNotFound();
            }
            return View(doiTac);
        }

        // --- 2. DELETE (Xác nhận Xóa) ---
        // GET: Admin/DoiTac/Delete/5
        public ActionResult Delete(int? id) 
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            DoiTac doiTac = db.DoiTacs.Find(id); 
            if (doiTac == null)
            {
                return HttpNotFound();
            }
            return View(doiTac);
        }

        // POST: Admin/DoiTac/Delete/5 (Thực thi xóa)
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id) 
        {
            DoiTac doiTac = db.DoiTacs.Find(id);


            db.DoiTacs.Remove(doiTac);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        public ActionResult Index()
        {
            return View(db.DoiTacs.ToList());
        }
    }
}