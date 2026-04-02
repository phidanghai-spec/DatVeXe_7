using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DatVeXe.Models;

namespace DatVeXe.Controllers
{
    public class TuyenXeController : Controller
    {
        private CNPMEntities3 db = new CNPMEntities3();

        // GET: TuyenXe
        public ActionResult Index()
        {
            return View(db.TuyenXes.ToList());
        }

        // GET: TuyenXe/Details/5
        public ActionResult Details(string id)
{
    if (string.IsNullOrWhiteSpace(id))
    {
        return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
    }

    id = id.Trim();

    TuyenXe tuyenXe = db.TuyenXes.Find(id);
    if (tuyenXe == null)
    {
        return HttpNotFound();
    }
    return View(tuyenXe);
}



        // GET: TuyenXe/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: TuyenXe/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        public ActionResult Create(TuyenXe model)
        {
            if (ModelState.IsValid)
            {
                model.MaTuyen = Guid.NewGuid().ToString().Substring(0, 8); // hoặc tạo thủ công
                db.TuyenXes.Add(model);
                db.SaveChanges();
                return RedirectToAction("Index", "Tuyenxe");
            }
            return View(model);
        }

        // GET: TuyenXe/Edit/5
        public ActionResult Edit(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            id = id.Trim();

            var tuyen = db.TuyenXes.FirstOrDefault(t => t.MaTuyen == id);
            if (tuyen == null)
                return HttpNotFound();

            return View(tuyen);
        }


        // POST: TuyenXe/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to, for 
        // more details see https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MaTuyen,DiemDi,DiemDen,KhoangCach")] TuyenXe tuyenXe)
        {
            if (ModelState.IsValid)
            {
                db.Entry(tuyenXe).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index", "Tuyenxe");
            }
            return View(tuyenXe);
        }


        // GET: TuyenXe/Delete/5
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            id = id.Trim();

            var tuyen = db.TuyenXes.FirstOrDefault(t => t.MaTuyen == id);
            if (tuyen == null)
                return HttpNotFound();

            return View(tuyen);
        }


        // POST: TuyenXe/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            id = id?.Trim();

            var tuyen = db.TuyenXes.FirstOrDefault(t => t.MaTuyen == id);
            if (tuyen == null)
                return HttpNotFound();

            db.TuyenXes.Remove(tuyen);
            db.SaveChanges();

            return RedirectToAction("Index");
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
