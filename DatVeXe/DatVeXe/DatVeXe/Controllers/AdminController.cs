using DatVeXe.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Mvc;
namespace DatVeXe.Controllers
{
    public class AdminController : Controller
    {
        private CNPMEntities3 db = new CNPMEntities3();

        // GET: Admin/TripManagement
        public ActionResult TripManagement()
        {
            if (Session["UserRole"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            // Nếu chỉ dùng cho demo, có thể giữ lại dòng này, còn thực tế nên bỏ đi
            // InitializeSampleData();

            // Dùng field db đã khai báo ở trên, không cần tạo mới
            var trips = db.ChuyenXes.Include(c => c.TuyenXe).ToList();
            return View(trips);
        }
        public ActionResult AddTrip()
        {
            if (Session["UserRole"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            InitializeSampleData();

            ViewBag.TuyenXes = db.TuyenXes.ToList().Select(t => new SelectListItem
            {
                Value = t.MaTuyen,
                Text = $"{t.DiemDi} - {t.DiemDen}"
            }).ToList();

            ViewBag.TuyenXeList = db.TuyenXes.ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddTrip(ChuyenXe chuyenXe)
        {
            // Parse Gia and NgayDi manually to bypass culture binding issues
            if (Request != null)
            {
                if (!string.IsNullOrEmpty(Request["Gia"]) && decimal.TryParse(Request["Gia"].Replace(",", ""), out decimal parsedGia))
                {
                    chuyenXe.Gia = parsedGia;
                }
                if (!string.IsNullOrEmpty(Request["NgayDi"]) && DateTime.TryParse(Request["NgayDi"], out DateTime parsedNgayDi))
                {
                    chuyenXe.NgayDi = parsedNgayDi;
                }
            }

            if (string.IsNullOrEmpty(chuyenXe.TrangThai))
            {
                chuyenXe.TrangThai = "Hoạt động";
            }

            ModelState.Remove("Gia");
            ModelState.Remove("NgayDi");

            if (ModelState.IsValid)
            {
                chuyenXe.MaChuyen = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

                db.ChuyenXes.Add(chuyenXe);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Thêm chuyến xe thành công!";
                return RedirectToAction("TripManagement");
            }

            ViewBag.TuyenXes = db.TuyenXes.ToList().Select(t => new SelectListItem
            {
                Value = t.MaTuyen,
                Text = $"{t.DiemDi} - {t.DiemDen}"
            }).ToList();

            ViewBag.TuyenXeList = db.TuyenXes.ToList();
            return View(chuyenXe);
        }

        // GET: Admin/EditTrip/5
        public ActionResult EditTrip(string id)
        {
            if (Session["UserRole"]?.ToString() != "Admin")
                return RedirectToAction("Login", "Account");

            string trimmedId = id?.Trim();
            var chuyenXe = db.ChuyenXes.Include(c => c.TuyenXe).FirstOrDefault(c => c.MaChuyen == trimmedId);

            if (chuyenXe == null)
                return HttpNotFound();

            // Tạo SelectList với format "DiemDi - DiemDen"
            var tuyenXes = db.TuyenXes.ToList().Select(t => new
            {
                MaTuyen = t.MaTuyen,
                DisplayText = $"{t.DiemDi} - {t.DiemDen}"
            }).ToList();

            ViewBag.TuyenXes = new SelectList(tuyenXes, "MaTuyen", "DisplayText");
            return View(chuyenXe);
        }

        // POST: Admin/EditTrip/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult EditTrip([Bind(Include = "MaChuyen,MaTuyen,GioKhoiHanh,SoLuongGhe,TrangThai,Gia,NgayDi")] ChuyenXe chuyenXe)
        {
            if (Request != null)
            {
                if (!string.IsNullOrEmpty(Request["Gia"]) && decimal.TryParse(Request["Gia"].Replace(",", ""), out decimal parsedGia))
                {
                    chuyenXe.Gia = parsedGia;
                }
                if (!string.IsNullOrEmpty(Request["NgayDi"]) && DateTime.TryParse(Request["NgayDi"], out DateTime parsedNgayDi))
                {
                    chuyenXe.NgayDi = parsedNgayDi;
                }
            }
            
            ModelState.Remove("Gia");
            ModelState.Remove("NgayDi");

            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(chuyenXe).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Cập nhật chuyến xe thành công!";
                    return RedirectToAction("TripManagement");
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Lỗi khi cập nhật: " + ex.Message);
                }
            }

            var tuyenXes = db.TuyenXes.ToList().Select(t => new
            {
                MaTuyen = t.MaTuyen,
                DisplayText = $"{t.DiemDi} - {t.DiemDen}"
            }).ToList();
            ViewBag.TuyenXes = new SelectList(tuyenXes, "MaTuyen", "DisplayText", chuyenXe.MaTuyen);
            return View(chuyenXe);
        }
        // POST: Admin/DeleteTrip/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteTrip(string id)
        {
            string trimmedId = id?.Trim();

            var chuyenXe = db.ChuyenXes.Find(trimmedId);

            if (chuyenXe == null)
                return HttpNotFound();

            try
            {
                // 1. Tìm và xóa tất cả các vé liên quan đến chuyến xe này
                var vesLienQuan = db.Ves.Where(v => v.MaChuyen == chuyenXe.MaChuyen).ToList();
                if (vesLienQuan.Any())
                {
                    db.Ves.RemoveRange(vesLienQuan); // Xóa tất cả các vé liên quan
                }

                // 2. Sau đó, xóa chuyến xe
                db.ChuyenXes.Remove(chuyenXe);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Xóa chuyến xe thành công!";
                return RedirectToAction("TripManagement");
            }
            catch (System.Data.Entity.Infrastructure.DbUpdateException ex)
            {
                // Log the exception (ex.InnerException, ex.Message)
                // Perhaps check for specific inner exceptions
                TempData["ErrorMessage"] = "Không thể xóa chuyến xe vì có lỗi liên quan đến dữ liệu. Vui lòng kiểm tra lại.";
                // Optionally, return to a view with more details
                return RedirectToAction("TripManagement");
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi xóa chuyến xe: " + ex.Message;
                // Optionally, return to a view with more details
                return RedirectToAction("TripManagement");
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        private void InitializeSampleData()
        {
            using (var db = new CNPMEntities3())
            {
                // Kiểm tra xem đã có dữ liệu trong bảng TuyenXe chưa
                if (!db.TuyenXes.Any())
                {
                    // Thêm một số tuyến xe mẫu
                    var tuyenXes = new List<TuyenXe>
            {
                new TuyenXe
                {
                    MaTuyen = "TX001",
                    DiemDi = "Sài Gòn",
                    DiemDen = "Đà Lạt",
                    KhoangCach = 300
                },
                new TuyenXe
                {
                    MaTuyen = "TX002",
                    DiemDi = "Sài Gòn",
                    DiemDen = "Nha Trang",
                    KhoangCach = 450
                },
                new TuyenXe
                {
                    MaTuyen = "TX003",
                    DiemDi = "Sài Gòn",
                    DiemDen = "Phan Thiết",
                    KhoangCach = 200
                },
                new TuyenXe
                {
                    MaTuyen = "TX004",
                    DiemDi = "Sài Gòn",
                    DiemDen = "Vũng Tàu",
                    KhoangCach = 120
                }
            };

                    db.TuyenXes.AddRange(tuyenXes);
                    db.SaveChanges();
                }
            }
        }
    }
}