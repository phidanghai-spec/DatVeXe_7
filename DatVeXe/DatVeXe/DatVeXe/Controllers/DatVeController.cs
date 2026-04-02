using DatVeXe.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace DatVeXe.Controllers
{
    public class DatVeController : Controller
    {
        private CNPMEntities3 db = new CNPMEntities3();

        // Chỉ Admin và Employee mới được vào
        private bool IsAuthorized()
        {
            var role = Session["UserRole"]?.ToString();
            return role == "Admin" || role == "Employee";
        }

        // GET: /DatVe — Danh sách tất cả đơn đặt vé
        public ActionResult Index(string tenKH = null, string maChuyen = null, string ngay = null)
        {
            if (!IsAuthorized())
                return RedirectToAction("Login", "Account");

            var query = from v in db.Ves
                        join cx in db.ChuyenXes on v.MaChuyen equals cx.MaChuyen
                        join tx in db.TuyenXes on cx.MaTuyen equals tx.MaTuyen
                        join kh in db.KhachHangs on v.MaKH equals kh.MaKH into khGroup
                        from kh in khGroup.DefaultIfEmpty()
                        select new DonDatVeViewModel
                        {
                            MaVe = v.MaVe,
                            ThoiGianDatVe = v.ThoiGianDatVe,
                            SoGhe = v.SoGhe,
                            MaKH = v.MaKH,
                            TenKhachHang = kh != null ? kh.Ten : "(Không rõ)",
                            SDT = kh != null ? kh.SDT : "",
                            Email = kh != null ? kh.Email : "",
                            MaChuyen = v.MaChuyen,
                            TuyenXe = tx.DiemDi + " → " + tx.DiemDen,
                            NgayDi = cx.NgayDi,
                            GioKhoiHanh = cx.GioKhoiHanh,
                            GiaVe = cx.Gia ?? 0,
                            MaNV = v.MaNV
                        };

            // Lọc theo tên KH
            if (!string.IsNullOrWhiteSpace(tenKH))
            {
                string kw = tenKH.Trim().ToLower();
                query = query.Where(x => x.TenKhachHang.ToLower().Contains(kw));
            }

            // Lọc theo mã chuyến
            if (!string.IsNullOrWhiteSpace(maChuyen))
            {
                string mc = maChuyen.Trim().ToUpper();
                query = query.Where(x => x.MaChuyen.Contains(mc));
            }

            // Lọc theo ngày đi
            if (!string.IsNullOrWhiteSpace(ngay) && DateTime.TryParse(ngay, out DateTime ngayDate))
            {
                query = query.Where(x => DbFunctions.TruncateTime(x.NgayDi) == ngayDate.Date);
            }

            var result = query.OrderByDescending(x => x.ThoiGianDatVe).ToList();

            ViewBag.TenKH = tenKH;
            ViewBag.MaChuyen = maChuyen;
            ViewBag.Ngay = ngay;
            ViewBag.TongVe = result.Count;
            ViewBag.TongDoanhThu = result.Sum(x => x.GiaVe);

            return View(result);
        }

        // GET: /DatVe/Details/{id}
        public ActionResult Details(string id)
        {
            if (!IsAuthorized())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(id))
                return HttpNotFound();

            var ve = db.Ves
                       .Include(v => v.ChuyenXe)
                       .Include(v => v.ChuyenXe.TuyenXe)
                       .Include(v => v.KhachHang)
                       .Include(v => v.NhanVien)
                       .Include(v => v.ThanhToan)
                       .FirstOrDefault(v => v.MaVe == id.Trim());

            if (ve == null)
                return HttpNotFound();

            var vm = new DonDatVeViewModel
            {
                MaVe = ve.MaVe,
                ThoiGianDatVe = ve.ThoiGianDatVe,
                SoGhe = ve.SoGhe,
                MaKH = ve.MaKH,
                TenKhachHang = ve.KhachHang?.Ten ?? "(Không rõ)",
                SDT = ve.KhachHang?.SDT,
                Email = ve.KhachHang?.Email,
                MaChuyen = ve.MaChuyen,
                TuyenXe = ve.ChuyenXe?.TuyenXe != null
                           ? ve.ChuyenXe.TuyenXe.DiemDi + " → " + ve.ChuyenXe.TuyenXe.DiemDen
                           : "",
                NgayDi = ve.ChuyenXe?.NgayDi,
                GioKhoiHanh = ve.ChuyenXe?.GioKhoiHanh,
                GiaVe = ve.ChuyenXe?.Gia ?? 0,
                MaNV = ve.MaNV,
                TenNhanVien = ve.NhanVien?.Ten,
                MaTT = ve.MaTT,
                PhuongThucThanhToan = ve.ThanhToan?.PhuongThuc,
                TrangThaiThanhToan = ve.ThanhToan?.TrangThai,
                NgayThanhToan = ve.ThanhToan?.NgayTT
            };

            return View(vm);
        }

        // GET: /DatVe/Create
        public ActionResult Create()
        {
            if (!IsAuthorized())
                return RedirectToAction("Login", "Account");

            var vm = BuildTaoDatVeViewModel(null);
            return View(vm);
        }

        // POST: /DatVe/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(TaoDatVeViewModel model)
        {
            if (!IsAuthorized())
                return RedirectToAction("Login", "Account");

            // Kiểm tra ghế đã đặt chưa
            if (db.Ves.Any(v => v.MaChuyen == model.MaChuyen && v.SoGhe == model.SoGhe))
            {
                ModelState.AddModelError("SoGhe", "Ghế này đã được đặt cho chuyến xe này.");
            }

            if (ModelState.IsValid)
            {
                var maVeMoi = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

                // Lấy MaNV của nhân viên đang đăng nhập nếu không chọn
                string maNV = model.MaNV;
                if (string.IsNullOrWhiteSpace(maNV))
                {
                    string username = Session["LoggedInUser"]?.ToString();
                    var nv = db.NhanViens.FirstOrDefault(x => x.TenDangNhap == username);
                    maNV = nv?.MaNV;
                }

                var ve = new Ve
                {
                    MaVe = maVeMoi,
                    MaChuyen = model.MaChuyen,
                    MaKH = model.MaKH,
                    SoGhe = model.SoGhe,
                    MaNV = maNV,
                    ThoiGianDatVe = DateTime.Now
                };

                db.Ves.Add(ve);
                db.SaveChanges();

                TempData["SuccessMessage"] = "Đặt vé thành công! Mã vé: " + maVeMoi;
                return RedirectToAction("Index");
            }

            // Nạp lại dropdowns nếu lỗi
            var vmError = BuildTaoDatVeViewModel(model);
            return View(vmError);
        }

        // GET: /DatVe/Edit/{id}
        public ActionResult Edit(string id)
        {
            if (!IsAuthorized())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(id))
                return HttpNotFound();

            var ve = db.Ves.Find(id.Trim());
            if (ve == null)
                return HttpNotFound();

            var model = new TaoDatVeViewModel
            {
                MaVe = ve.MaVe,
                MaKH = ve.MaKH,
                MaChuyen = ve.MaChuyen,
                SoGhe = ve.SoGhe,
                MaNV = ve.MaNV
            };

            var vm = BuildTaoDatVeViewModel(model);
            return View(vm);
        }

        // POST: /DatVe/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(TaoDatVeViewModel model)
        {
            if (!IsAuthorized())
                return RedirectToAction("Login", "Account");

            // Kiểm tra ghế đã đặt bởi vé khác chưa
            if (db.Ves.Any(v => v.MaChuyen == model.MaChuyen
                                && v.SoGhe == model.SoGhe
                                && v.MaVe != model.MaVe))
            {
                ModelState.AddModelError("SoGhe", "Ghế này đã được đặt cho chuyến xe này bởi vé khác.");
            }

            if (ModelState.IsValid)
            {
                var ve = db.Ves.Find(model.MaVe.Trim());
                if (ve == null)
                    return HttpNotFound();

                ve.MaKH = model.MaKH;
                ve.MaChuyen = model.MaChuyen;
                ve.SoGhe = model.SoGhe;
                ve.MaNV = model.MaNV;

                db.SaveChanges();

                TempData["SuccessMessage"] = "Cập nhật vé thành công!";
                return RedirectToAction("Index");
            }

            var vmError = BuildTaoDatVeViewModel(model);
            return View(vmError);
        }

        // POST: /DatVe/Delete/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string id)
        {
            if (Session["UserRole"]?.ToString() != "Admin")
            {
                TempData["ErrorMessage"] = "Chỉ Admin mới có quyền xóa đặt vé.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(id))
                return HttpNotFound();

            var ve = db.Ves.Find(id.Trim());
            if (ve == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy vé.";
                return RedirectToAction("Index");
            }

            try
            {
                db.Ves.Remove(ve);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Xóa vé " + id + " thành công!";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Lỗi khi xóa vé: " + ex.Message;
            }

            return RedirectToAction("Index");
        }

        // GET: /DatVe/GetGheTrong?maChuyen=...&maVe=...  (AJAX)
        [HttpGet]
        public JsonResult GetGheTrong(string maChuyen, string maVe = null)
        {
            if (string.IsNullOrWhiteSpace(maChuyen))
                return Json(new List<string>(), JsonRequestBehavior.AllowGet);

            var chuyen = db.ChuyenXes.Find(maChuyen);
            if (chuyen == null)
                return Json(new List<string>(), JsonRequestBehavior.AllowGet);

            int soLuong = chuyen.SoLuongGhe ?? 40;
            var daDat = db.Ves
                          .Where(v => v.MaChuyen == maChuyen && v.MaVe != maVe)
                          .Select(v => v.SoGhe)
                          .ToList();

            var gheTrong = Enumerable.Range(1, soLuong)
                                     .Select(i => i.ToString())
                                     .Where(s => !daDat.Contains(s))
                                     .ToList();

            return Json(gheTrong, JsonRequestBehavior.AllowGet);
        }

        // ---------- Helpers ----------

        private TaoDatVeViewModel BuildTaoDatVeViewModel(TaoDatVeViewModel existing)
        {
            var model = existing ?? new TaoDatVeViewModel();

            // Danh sách khách hàng
            model.DanhSachKhachHang = db.KhachHangs.ToList()
                .Select(kh => new SelectListItem
                {
                    Value = kh.MaKH,
                    Text = kh.Ten + " (" + kh.SDT + ")",
                    Selected = kh.MaKH == model.MaKH
                });

            // Danh sách chuyến xe còn hoạt động
            model.DanhSachChuyenXe = db.ChuyenXes
                .Include(cx => cx.TuyenXe)
                .Where(cx => cx.NgayDi >= DbFunctions.TruncateTime(DateTime.Now))
                .ToList()
                .Select(cx => new SelectListItem
                {
                    Value = cx.MaChuyen,
                    Text = (cx.TuyenXe != null
                            ? cx.TuyenXe.DiemDi + " → " + cx.TuyenXe.DiemDen
                            : cx.MaChuyen)
                           + " | "
                           + (cx.NgayDi.HasValue ? cx.NgayDi.Value.ToString("dd/MM/yyyy") : "")
                           + " | " + (cx.GioKhoiHanh.HasValue ? cx.GioKhoiHanh.Value.ToString(@"hh\:mm") : "")
                           + " | " + string.Format("{0:N0}đ", cx.Gia ?? 0),
                    Selected = cx.MaChuyen == model.MaChuyen
                });

            // Danh sách nhân viên
            model.DanhSachNhanVien = db.NhanViens.ToList()
                .Select(nv => new SelectListItem
                {
                    Value = nv.MaNV,
                    Text = nv.Ten + " (" + nv.ChucVu + ")",
                    Selected = nv.MaNV == model.MaNV
                });

            // Ghế còn trống (ghế từ 1 đến SoLuongGhe của chuyến, trừ ghế đã đặt)
            if (!string.IsNullOrWhiteSpace(model.MaChuyen))
            {
                var chuyen = db.ChuyenXes.Find(model.MaChuyen);
                if (chuyen != null)
                {
                    int soLuong = chuyen.SoLuongGhe ?? 40;
                    var daDat = db.Ves
                                  .Where(v => v.MaChuyen == model.MaChuyen && v.MaVe != model.MaVe)
                                  .Select(v => v.SoGhe)
                                  .ToList();
                    model.SoGheTrong = Enumerable.Range(1, soLuong)
                                                 .Select(i => i.ToString())
                                                 .Where(s => !daDat.Contains(s))
                                                 .ToList();
                }
            }
            else
            {
                model.SoGheTrong = new List<string>();
            }

            return model;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                db.Dispose();
            base.Dispose(disposing);
        }
    }
}
