using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DatVeXe.Models; // Thêm dòng này để dùng DbContext và model
using System.Data.Entity; // Nếu cần dùng Include
namespace DatVeXe.Controllers
{
    public class HomeController : Controller
    {
        CNPMEntities3 db = new CNPMEntities3(); // Khởi tạo DbContext
        public ActionResult Index()
        {
            // Lấy danh sách chuyến xe, bao gồm cả thông tin tuyến xe (nếu có liên kết)
            var chuyenXes = db.ChuyenXes.Include(cx => cx.TuyenXe).ToList();
            ViewBag.IsSearchResult = false;
            return View(chuyenXes); // Truyền sang view
            
        }

        // Action này chỉ dành cho Admin
        public ActionResult AdminDashboard()
        {
            // Kiểm tra xem người dùng đã đăng nhập chưa
            if (Session["LoggedInUser"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Kiểm tra xem người dùng có Role là "Admin" không
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Admin")
            {
                ViewBag.Message = "Chào mừng Admin, " + Session["LoggedInUser"].ToString() + "!";
                var chuyenXes = db.ChuyenXes.Include(cx => cx.TuyenXe).ToList();
                return View(chuyenXes); // Truyền model vào view
            }
            else
            {
                ViewBag.ErrorMessage = "Bạn không có quyền truy cập trang này.";
                return RedirectToAction("Index", "Home");
            }
        }
        // Action này chỉ dành cho Nhân viên
        // [Authorize(Roles = "Employee")] // Có thể thêm nếu bạn dùng Authorize Attribute
        public ActionResult EmployeeDashboard()
        {
            // Kiểm tra xem người dùng đã đăng nhập chưa
            if (Session["LoggedInUser"] == null)
            {
                return RedirectToAction("Login", "Account"); // Chưa đăng nhập, chuyển hướng đến trang đăng nhập
            }

            // Kiểm tra xem người dùng có Role là "Employee" không
            if (Session["UserRole"] != null && Session["UserRole"].ToString() == "Employee")
            {
                ViewBag.Message = "Chào mừng Nhân viên, " + Session["LoggedInUser"].ToString() + "!";
                // SỬA: Chỉ định rõ đường dẫn đến View vì nó nằm trong Views/Employee/
                return View("~/Views/Employee/EmployeeDashboard.cshtml"); //
            }
            else
            {
                // Không phải Employee, chuyển hướng đến trang không có quyền hoặc trang chủ
                ViewBag.ErrorMessage = "Bạn không có quyền truy cập trang này.";
                return RedirectToAction("Index", "Home");
            }
        }
        public ActionResult Search(string diemDi, string diemDen, DateTime? ngayDi)
        {
            var chuyenXes = db.ChuyenXes.Include(x => x.TuyenXe).AsQueryable();

            if (!string.IsNullOrWhiteSpace(diemDi))
            {
                string normalizedDiemDi = diemDi.Trim().ToLower();
                chuyenXes = chuyenXes.Where(x =>
                    x.TuyenXe.DiemDi.Trim().ToLower().Contains(normalizedDiemDi));
            }

            if (!string.IsNullOrWhiteSpace(diemDen))
            {
                string normalizedDiemDen = diemDen.Trim().ToLower();
                chuyenXes = chuyenXes.Where(x =>
                    x.TuyenXe.DiemDen.Trim().ToLower().Contains(normalizedDiemDen));
            }

            if (ngayDi.HasValue)
            {
                var ngay = ngayDi.Value.Date;
                chuyenXes = chuyenXes.Where(x => System.Data.Entity.DbFunctions.TruncateTime(x.NgayDi) == ngay);
            }

            var result = chuyenXes.ToList();
            ViewBag.IsSearchResult = true;
            return View("Index", result);
        }

    }
}