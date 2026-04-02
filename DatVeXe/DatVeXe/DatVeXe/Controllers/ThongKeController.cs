using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DatVeXe.Models;
using System.Web.Mvc.Filters;

namespace DatVeXe.Controllers
{
    public class ThongKeController : Controller
    {
        private CNPMEntities3 db = new CNPMEntities3();

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            Response.ContentEncoding = System.Text.Encoding.UTF8;
            Response.HeaderEncoding = System.Text.Encoding.UTF8;
            base.OnActionExecuting(filterContext);
        }

        // GET: ThongKe
        public ActionResult Index()
        {
            return View();
        }
        
        // Test action
        public ActionResult Test()
        {
            return Content("ThongKe Controller is working!");
        }

        // 1. Báo cáo số lượng vé theo tuyến/ngày
        public ActionResult BaoCaoVe(string ngayTu = null, string ngayDen = null, string maTuyen = null)
        {
            var query = from v in db.Ves
                       join cx in db.ChuyenXes on v.MaChuyen equals cx.MaChuyen
                       join tx in db.TuyenXes on cx.MaTuyen equals tx.MaTuyen
                       select new
                       {
                           Tuyen = tx.DiemDi + " - " + tx.DiemDen,
                           NgayDi = cx.NgayDi,
                           MaVe = v.MaVe
                       };

            // Lọc theo ngày
            if (!string.IsNullOrEmpty(ngayTu))
            {
                DateTime ngayTuDate = DateTime.Parse(ngayTu);
                query = query.Where(x => x.NgayDi >= ngayTuDate);
            }

            if (!string.IsNullOrEmpty(ngayDen))
            {
                DateTime ngayDenDate = DateTime.Parse(ngayDen);
                query = query.Where(x => x.NgayDi <= ngayDenDate);
            }

            // Lọc theo tuyến
            if (!string.IsNullOrEmpty(maTuyen))
            {
                query = query.Where(x => x.Tuyen.Contains(maTuyen));
            }

            var result = query.GroupBy(x => new { x.Tuyen, x.NgayDi })
                             .Select(g => new BaoCaoVeViewModel
                             {
                                 Tuyen = g.Key.Tuyen,
                                 NgayDi = g.Key.NgayDi,
                                 SoLuongVe = g.Count()
                             })
                             .OrderByDescending(x => x.NgayDi)
                             .ToList();

            ViewBag.NgayTu = ngayTu;
            ViewBag.NgayDen = ngayDen;
            ViewBag.MaTuyen = maTuyen;
            ViewBag.DanhSachTuyen = db.TuyenXes.Select(t => t.DiemDi + " - " + t.DiemDen).ToList();

            return View(result);
        }

        // 2. Báo cáo doanh thu theo ngày/tháng
        public ActionResult BaoCaoDoanhThu(string ngayTu = null, string ngayDen = null, string loaiThongKe = "ngay")
        {
            var query = from v in db.Ves
                       join cx in db.ChuyenXes on v.MaChuyen equals cx.MaChuyen
                       where cx.Gia.HasValue
                       select new
                       {
                           NgayDi = cx.NgayDi,
                           Gia = cx.Gia.Value
                       };

            // Lọc theo ngày
            if (!string.IsNullOrEmpty(ngayTu))
            {
                DateTime ngayTuDate = DateTime.Parse(ngayTu);
                query = query.Where(x => x.NgayDi >= ngayTuDate);
            }

            if (!string.IsNullOrEmpty(ngayDen))
            {
                DateTime ngayDenDate = DateTime.Parse(ngayDen);
                query = query.Where(x => x.NgayDi <= ngayDenDate);
            }

            List<BaoCaoDoanhThuViewModel> result;
            if (loaiThongKe == "thang")
            {
                // Thống kê theo tháng
                var raw = query.GroupBy(x => new { Nam = x.NgayDi.Value.Year, Thang = x.NgayDi.Value.Month })
                             .Select(g => new
                             {
                                 Nam = g.Key.Nam,
                                 Thang = g.Key.Thang,
                                 TongDoanhThu = g.Sum(x => x.Gia),
                                 SoChuyen = g.Count(),
                                 TrungBinhChuyen = g.Count() > 0 ? g.Sum(x => x.Gia) / g.Count() : 0
                             })
                             .OrderByDescending(x => x.Nam).ThenByDescending(x => x.Thang)
                             .ToList();

                result = raw.Select(x => new BaoCaoDoanhThuViewModel
                {
                    NgayThang = x.Thang + "/" + x.Nam,
                    TongDoanhThu = x.TongDoanhThu,
                    SoChuyen = x.SoChuyen,
                    TrungBinhChuyen = x.TrungBinhChuyen
                }).ToList();
            }
            else
            {
                // Thống kê theo ngày
                var raw = query.GroupBy(x => x.NgayDi)
                             .Select(g => new
                             {
                                 Ngay = g.Key,
                                 TongDoanhThu = g.Sum(x => x.Gia),
                                 SoChuyen = g.Count(),
                                 TrungBinhChuyen = g.Count() > 0 ? g.Sum(x => x.Gia) / g.Count() : 0
                             })
                             .OrderByDescending(x => x.Ngay)
                             .ToList();

                result = raw.Select(x => new BaoCaoDoanhThuViewModel
                {
                    NgayThang = x.Ngay.HasValue ? x.Ngay.Value.ToString("dd/MM/yyyy") : "",
                    TongDoanhThu = x.TongDoanhThu,
                    SoChuyen = x.SoChuyen,
                    TrungBinhChuyen = x.TrungBinhChuyen
                }).ToList();
            }

            ViewBag.NgayTu = ngayTu;
            ViewBag.NgayDen = ngayDen;
            ViewBag.LoaiThongKe = loaiThongKe;

            return View(result);
        }

        // 3. Danh sách vé theo ngày
        public ActionResult DanhSachVeNgay(string ngay = null)
        {
            if (string.IsNullOrEmpty(ngay))
            {
                ngay = DateTime.Now.ToString("yyyy-MM-dd");
            }

            DateTime ngayDate = DateTime.Parse(ngay);

            var result = from v in db.Ves
                        join kh in db.KhachHangs on v.MaKH equals kh.MaKH
                        join cx in db.ChuyenXes on v.MaChuyen equals cx.MaChuyen
                        join tx in db.TuyenXes on cx.MaTuyen equals tx.MaTuyen
                        where cx.NgayDi == ngayDate
                        select new DanhSachVeNgayViewModel
                        {
                            MaVe = v.MaVe,
                            TenKhachHang = kh.Ten,
                            SDT = kh.SDT,
                            SoGhe = v.SoGhe,
                            TuyenXe = tx.DiemDi + " - " + tx.DiemDen,
                            GioKhoiHanh = cx.GioKhoiHanh,
                            GiaVe = cx.Gia ?? 0,
                            TrangThai = "Đã đặt"
                        };

            var danhSachVe = result.OrderBy(x => x.GioKhoiHanh).ToList();

            ViewBag.Ngay = ngay;
            ViewBag.TongVe = danhSachVe.Count;
            ViewBag.TongDoanhThu = danhSachVe.Sum(x => x.GiaVe);

            return View(danhSachVe);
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