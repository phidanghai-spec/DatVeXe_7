using DatVeXe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using System.Data.Entity;

namespace DatVeXe.Controllers
{
    public class CustomerController : Controller
    {
        // Lấy danh sách user từ Application state (giống AccountController)
        private List<User> GetUsers()
        {
            return HttpContext.Application["Users"] as List<User>;
        }

        // GET: Customer/Profile
        [HttpGet]
        public ActionResult Profile()
        {
            if (Session["LoggedInUser"] == null || Session["UserRole"]?.ToString() != "Customer")
            {
                return RedirectToAction("Login", "Account");
            }

            string username = Session["LoggedInUser"].ToString();

            using (var db = new CNPMEntities3())
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
                if (kh == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                // Map dữ liệu từ KhachHang sang model User để truyền cho view
                var user = new User
                {
                    Id = 0, // Set default value for Id
                    Username = kh.TenDangNhap,
                    Password = kh.MatKhau, // Set password from database
                    FullName = kh.Ten,
                    Email = kh.Email,
                    PhoneNumber = kh.SDT,
                    Address = kh.DiaChi,
                    Role = "Customer"
                };

                return View(user); // Sẽ tự động tìm Views/Customer/Profile.cshtml
            }
        }

        [HttpGet]
        public ActionResult Edit()
        {
            if (Session["LoggedInUser"] == null || Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Account");

            string username = Session["LoggedInUser"].ToString();
            using (var db = new CNPMEntities3())
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
                if (kh == null)
                    return RedirectToAction("Login", "Account");

                var user = new User
                {
                    Id = 0, // Set default value for Id
                    Username = kh.TenDangNhap,
                    Password = kh.MatKhau, // Set password from database
                    FullName = kh.Ten,
                    Email = kh.Email,
                    PhoneNumber = kh.SDT,
                    Address = kh.DiaChi,
                    Role = "Customer"
                };
                return View(user);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(User model)
        {
            if (Session["LoggedInUser"] == null || Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Account");

            // Debug: Log ModelState errors
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    System.Diagnostics.Debug.WriteLine($"ModelState Error: {error.ErrorMessage}");
                }
            }

            if (ModelState.IsValid)
            {
                string username = Session["LoggedInUser"].ToString();
                using (var db = new CNPMEntities3())
                {
                    var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
                    if (kh == null)
                        return RedirectToAction("Login", "Account");

                    // Kiểm tra email hoặc số điện thoại đã tồn tại cho user khác chưa
                    if (db.KhachHangs.Any(x => x.MaKH != kh.MaKH && x.Email == model.Email))
                    {
                        ModelState.AddModelError("Email", "Email đã được sử dụng bởi tài khoản khác.");
                        return View(model);
                    }
                    if (db.KhachHangs.Any(x => x.MaKH != kh.MaKH && x.SDT == model.PhoneNumber))
                    {
                        ModelState.AddModelError("PhoneNumber", "Số điện thoại đã được sử dụng bởi tài khoản khác.");
                        return View(model);
                    }

                    // Cập nhật thông tin
                    kh.Ten = model.FullName;
                    kh.Email = model.Email;
                    kh.SDT = model.PhoneNumber;
                    kh.DiaChi = model.Address;

                    db.SaveChanges();

                    TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                    return RedirectToAction("Profile");
                }
            }
            return View(model);
        }
        // GET: Customer/ChangePassword
        [HttpGet]
        public ActionResult ChangePassword()
        {
            if (Session["LoggedInUser"] == null || Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Account");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            if (Session["LoggedInUser"] == null || Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Account");

            string username = Session["LoggedInUser"].ToString();
            using (var db = new CNPMEntities3())
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
                if (kh == null)
                    return RedirectToAction("Login", "Account");

                // Kiểm tra mật khẩu hiện tại
                if (kh.MatKhau != currentPassword)
                {
                    ModelState.AddModelError("currentPassword", "Mật khẩu hiện tại không đúng.");
                    return View();
                }

                // Kiểm tra xác nhận mật khẩu mới
                if (newPassword != confirmPassword)
                {
                    ModelState.AddModelError("confirmPassword", "Xác nhận mật khẩu không khớp.");
                    return View();
                }

                // Kiểm tra độ dài mật khẩu mới
                if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
                {
                    ModelState.AddModelError("newPassword", "Mật khẩu mới phải có ít nhất 6 ký tự.");
                    return View();
                }

                // Cập nhật mật khẩu
                kh.MatKhau = newPassword;
                db.SaveChanges();

                TempData["SuccessMessage"] = "Đổi mật khẩu thành công!";
                return RedirectToAction("Profile");
            }
        }

        // GET: Customer/MyBookings
        [HttpGet]
        public ActionResult MyBookings()
        {
            if (Session["LoggedInUser"] == null || Session["UserRole"]?.ToString() != "Customer")
            {
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để xem lịch sử đặt vé.";
                return RedirectToAction("Login", "Account");
            }

            // Lấy MaKH từ Session (được set trong TicketController.Book)
            string customerId = Session["MaKH"]?.ToString();
            if (string.IsNullOrEmpty(customerId))
            {
                // Fallback: Tra DB theo username
                string username = Session["LoggedInUser"].ToString();
                using (var db = new CNPMEntities3())
                {
                    var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
                    if (kh != null)
                    {
                        customerId = kh.MaKH;
                        Session["MaKH"] = customerId;
                    }
                }
            }

            if (string.IsNullOrEmpty(customerId))
            {
                TempData["ErrorMessage"] = "Không tìm thấy thông tin khách hàng. Vui lòng đăng nhập lại.";
                return RedirectToAction("Login", "Account");
            }

            using (var db = new CNPMEntities3())
            {
                var bookedTickets = db.Ves
                                      .Where(v => v.MaKH == customerId)
                                      .Include(v => v.ChuyenXe)
                                      .Include(v => v.ChuyenXe.TuyenXe)
                                      .Include(v => v.ThanhToan)
                                      .OrderByDescending(v => v.ThoiGianDatVe)
                                      .Select(v => new BookingHistoryViewModel
                                      {
                                          MaVe = v.MaVe,
                                          MaChuyen = v.MaChuyen,
                                          TripRoute = v.ChuyenXe.TuyenXe.DiemDi + " → " + v.ChuyenXe.TuyenXe.DiemDen,
                                          DepartureTime = v.ChuyenXe.GioKhoiHanh,
                                          SeatNumber = v.SoGhe,
                                          BookingDate = v.ThoiGianDatVe,
                                          PaymentStatus = v.ThanhToan.TrangThai,
                                          TicketPrice = v.ChuyenXe.Gia
                                      })
                                      .ToList();

                return View(bookedTickets);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CancelBooking(string maVe)
        {
            using (var db = new CNPMEntities3())
            {
                var ve = db.Ves.FirstOrDefault(v => v.MaVe == maVe);
                if (ve == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy vé.";
                    return RedirectToAction("MyBookings");
                }
                var chuyenXe = db.ChuyenXes.FirstOrDefault(c => c.MaChuyen == ve.MaChuyen);
                if (chuyenXe == null || !chuyenXe.NgayDi.HasValue)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy thông tin chuyến xe.";
                    return RedirectToAction("MyBookings");
                }
                var now = DateTime.Now.Date;
                var ngayDi = chuyenXe.NgayDi.Value.Date;
                if ((ngayDi - now).TotalDays < 2)
                {
                    TempData["ErrorMessage"] = "Vé chỉ được hủy trước khi xe khởi hành 2 ngày.";
                    return RedirectToAction("MyBookings");
                }
                db.Ves.Remove(ve);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Hủy vé thành công!";
                return RedirectToAction("MyBookings");
            }
        }
    }
}