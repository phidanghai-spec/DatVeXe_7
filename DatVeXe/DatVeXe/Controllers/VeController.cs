using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using DatVeXe.Models;

namespace DatVeXe.Controllers
{
    public class VeController : Controller
    {
        private CNPMEntities2 db = new CNPMEntities2();

        // GET: Ve/ChonGhe?maChuyen=...
        public ActionResult ChonGhe(string maChuyen)
        {
            // Kiểm tra đăng nhập
            if (Session["LoggedInUser"] == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đặt vé!";
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra mã chuyến có hợp lệ không
            if (string.IsNullOrEmpty(maChuyen))
            {
                TempData["ErrorMessage"] = "Mã chuyến xe không hợp lệ!";
                return RedirectToAction("Index", "Home");
            }

            // Lấy thông tin chuyến xe
            var chuyenXe = db.ChuyenXes.Include(c => c.TuyenXe).FirstOrDefault(c => c.MaChuyen == maChuyen);
            if (chuyenXe == null)
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin chuyến xe!";
                return RedirectToAction("Index", "Home");
            }

            // Lấy danh sách vé đã đặt cho chuyến này
            var veList = db.Ves.Where(v => v.MaChuyen == maChuyen).ToList();
            // Lấy danh sách ghế đã đặt từ session (demo)
            var bookedSeats = Session["BookedSeats_" + maChuyen] as List<string> ?? new List<string>();
            
            ViewBag.MaChuyen = maChuyen;
            ViewBag.ChuyenXe = chuyenXe;
            ViewBag.BookedSeats = bookedSeats;
            ViewBag.SoLuongGhe = chuyenXe.SoLuongGhe ?? 12; // Sử dụng số ghế từ database, fallback về 12
            return View();
        }

        [HttpPost]
        public ActionResult ChonGhe(string maChuyen, string soGhe)
        {
            // Kiểm tra đăng nhập
            if (Session["LoggedInUser"] == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để đặt vé!";
                return RedirectToAction("Login", "Account");
            }

            // Lưu ghế đã đặt vào session (demo)
            var key = "BookedSeats_" + maChuyen;
            var bookedSeats = Session[key] as List<string> ?? new List<string>();
            bookedSeats.Add(soGhe);
            Session[key] = bookedSeats;
            // Tạo vé mới (không lưu số ghế vào DB)
            var ve = new Ve
            {
                MaVe = Guid.NewGuid().ToString().Substring(0, 8),
                MaChuyen = maChuyen,
                MaKH = Session["LoggedInUser"].ToString(), // Lấy từ session thực tế
                ThoiGianDatVe = DateTime.Now
            };
            db.Ves.Add(ve);
            db.SaveChanges();
            Session["CurrentVeId"] = ve.MaVe;
            Session["CurrentSoGhe"] = soGhe;
            return RedirectToAction("ThanhToan");
        }

        // GET: Ve/ThanhToan
        public ActionResult ThanhToan()
        {
            // Kiểm tra đăng nhập
            if (Session["LoggedInUser"] == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để thanh toán!";
                return RedirectToAction("Login", "Account");
            }

            var veId = Session["CurrentVeId"] as string;
            var soGhe = Session["CurrentSoGhe"] as string;
            ViewBag.VeId = veId;
            ViewBag.SoGhe = soGhe;
            return View();
        }

        [HttpPost]
        public ActionResult ThanhToan(string confirm)
        {
            // Kiểm tra đăng nhập
            if (Session["LoggedInUser"] == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để thanh toán!";
                return RedirectToAction("Login", "Account");
            }

            // Xác nhận thanh toán (demo)
            return RedirectToAction("ThanhCong");
        }

        public ActionResult ThanhCong()
        {
            // Kiểm tra đăng nhập
            if (Session["LoggedInUser"] == null)
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập!";
                return RedirectToAction("Login", "Account");
            }

            return View();
        }
    }
} 