using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DatVeXe.Models;
using System.Web.Security;

namespace DatVeXe.Controllers
{
    public class AccountController : Controller
    {
        // Sử dụng Application state để lưu trữ users (persistent trong suốt vòng đời của ứng dụng)
        private List<User> GetUsers()
        {
            var users = HttpContext.Application["Users"] as List<User>;
            if (users == null)
            {
                users = new List<User>
                {
                    new User {
                        Id = 1,
                        Username = "admin",
                        Password = "adminpassword",
                        Role = "Admin",
                        FullName = "Administrator",
                        Email = "admin@example.com",
                        PhoneNumber = "0123456789",
                        Address = "Admin Address"
                    },
                    new User {
                        Id = 2,
                        Username = "customer1",
                        Password = "customer123",
                        Role = "Customer",
                        FullName = "Customer One",
                        Email = "customer1@example.com",
                        PhoneNumber = "0987654321",
                        Address = "Customer Address"
                    },
                    new User {
                        Id = 3,
                        Username = "employee1",
                        Password = "employee123",
                        Role = "Employee",
                        FullName = "Employee One",
                        Email = "employee1@example.com",
                        PhoneNumber = "0111222333",
                        Address = "Employee Address"
                    },
                    new User {
                        Id = 4,
                        Username = "employee2",
                        Password = "employee456",
                        Role = "Employee",
                        FullName = "Employee Two",
                        Email = "employee2@example.com",
                        PhoneNumber = "0444555666",
                        Address = "Employee Address 2"
                    }
                };
                HttpContext.Application["Users"] = users;
            }
            return users;
        }
        // Thêm vào AccountController.cs
        private void InitializeAdminAccount()
        {
            using (var db = new CNPMEntities3())
            {
                var admin = db.NhanViens.FirstOrDefault(x => x.TenDangNhap == "admin");
                if (admin == null)
                {
                    // Tạo mới tài khoản admin
                    db.NhanViens.Add(new NhanVien
                    {
                        MaNV = "NV" + Guid.NewGuid().ToString().Substring(0, 8),
                        Ten = "Administrator",
                        TenDangNhap = "admin",
                        MatKhau = "adminpassword",
                        ChucVu = "Admin",   // PHẢI là "Admin" để logic Login hoạt động đúng
                        Email = "admin@example.com",
                        SDT = "0123456789"
                    });
                    db.SaveChanges();
                }
                else if (admin.ChucVu != "Admin")
                {
                    // Sửa ChucVu nếu bị lưu sai (ví dụ "Quan ly" thay vì "Admin")
                    admin.ChucVu = "Admin";
                    db.SaveChanges();
                }

                var employee = db.NhanViens.FirstOrDefault(x => x.TenDangNhap == "employee_test");
                if (employee == null)
                {
                    db.NhanViens.Add(new NhanVien
                    {
                        MaNV = "NV" + Guid.NewGuid().ToString().Substring(0, 8),
                        Ten = "Test Employee",
                        TenDangNhap = "employee_test",
                        MatKhau = "123456",
                        ChucVu = "Employee",
                        Email = "employee@example.com",
                        SDT = "0999999999"
                    });
                    db.SaveChanges();
                }

                var customer = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == "duy");
                if (customer == null)
                {
                    db.KhachHangs.Add(new KhachHang
                    {
                        MaKH = "KH" + Guid.NewGuid().ToString().Substring(0, 8),
                        Ten = "Trần Đăng Duy",
                        TenDangNhap = "duy",
                        MatKhau = "12345678",
                        Email = "duy@gmail.com",
                        SDT = "0901234567",
                        DiaChi = "TPHCM"
                    });
                    db.SaveChanges();
                }
            }
        }
        // GET: Account/Register
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        // POST: Account/Register
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(User model)
        {

            if (ModelState.IsValid)
            {
                using (var db = new CNPMEntities3())
                {
                    // Kiểm tra username/email/sdt đã tồn tại chưa
                    if (db.KhachHangs.Any(x => x.TenDangNhap == model.Username))
                    {
                        ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
                        return View(model);
                    }
                    if (db.KhachHangs.Any(x => x.Email == model.Email))
                    {
                        ModelState.AddModelError("Email", "Địa chỉ Email đã tồn tại.");
                        return View(model);
                    }
                    if (db.KhachHangs.Any(x => x.SDT == model.PhoneNumber))
                    {
                        ModelState.AddModelError("PhoneNumber", "Số điện thoại đã tồn tại.");
                        return View(model);
                    }

                    // Tạo mã khách hàng mới (ví dụ: KH001, KH002,...)
                    string newMaKH = "KH" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

                    var kh = new KhachHang
                    {
                        MaKH = newMaKH,
                        Ten = model.FullName,
                        SDT = model.PhoneNumber,
                        Email = model.Email,
                        DiaChi = model.Address,
                        TenDangNhap = model.Username,
                        MatKhau = model.Password // Nên hash mật khẩu!
                    };
                    db.KhachHangs.Add(kh);
                    db.SaveChanges();

                    ViewBag.SuccessMessage = "Đăng ký thành công! Vui lòng đăng nhập.";
                    return RedirectToAction("Login");
                }
            }
            return View(model);
        }

        // GET: Account/Login
        [HttpGet]
        public ActionResult Login()
        {
            InitializeAdminAccount(); // Gọi phương thức khởi tạo admin
            
            // Xóa thông báo lỗi sau khi hiển thị
            if (Session["ErrorMessage"] != null)
            {
                Session.Remove("ErrorMessage");
            }
            
            return View();
        }

        // POST: Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(User model, string returnUrl)
        {
            ModelState.Remove("FullName");
            ModelState.Remove("Email");
            ModelState.Remove("PhoneNumber");
            ModelState.Remove("Address");

            if (ModelState.IsValid)
            {
                using (var db = new CNPMEntities3())
                {
                    var khachHang = db.KhachHangs.FirstOrDefault(x =>
                        x.TenDangNhap == model.Username &&
                        x.MatKhau == model.Password);

                    if (khachHang != null)
                    {
                        FormsAuthentication.SetAuthCookie(khachHang.TenDangNhap, false);
                        Session["LoggedInUser"] = khachHang.TenDangNhap;
                        Session["UserRole"] = "Customer";
                        Session["UserId"] = khachHang.MaKH;
                        
                        // Kiểm tra returnUrl và chuyển hướng
                        if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                        {
                            return Redirect(returnUrl);
                        }
                        return RedirectToAction("Index", "Home");
                    }

                    // Kiểm tra trong bảng NhanVien nếu không tìm thấy trong KhachHang
                    var nhanVien = db.NhanViens.FirstOrDefault(x =>
                        x.TenDangNhap == model.Username &&
                        x.MatKhau == model.Password);

                    if (nhanVien != null)
                    {
                        FormsAuthentication.SetAuthCookie(nhanVien.TenDangNhap, false);
                        Session["LoggedInUser"] = nhanVien.TenDangNhap;
                        Session["UserRole"] = nhanVien.ChucVu == "Admin" ? "Admin" : "Employee";
                        Session["UserId"] = nhanVien.MaNV;

                        if (nhanVien.ChucVu == "Admin")
                            return RedirectToAction("AdminDashboard", "Home");
                        else
                            return RedirectToAction("EmployeeDashboard", "Home");
                    }

                    ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng.");
                }
            }
            return View(model);
        }

        // GET: Account/Logout
        [HttpGet]
        public ActionResult Logout()
        {
            FormsAuthentication.SignOut();
            Session.Clear();
            Session.Abandon();
            return RedirectToAction("Index", "Home");
        }

        // Method để hash password (bạn nên implement điều này)
        private string HashPassword(string password)
        {
            // Sử dụng BCrypt hoặc các thư viện hash khác
            // Ví dụ: return BCrypt.Net.BCrypt.HashPassword(password);
            return password; // Tạm thời return plain text
        }

        [HttpGet]
        public ActionResult Profile()
        {
            if (Session["LoggedInUser"] == null)
            {
                return RedirectToAction("Login");
            }

            string username = Session["LoggedInUser"].ToString();
            using (var db = new CNPMEntities3())
            {
                var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
                if (kh == null)
                    return RedirectToAction("Login");

                var user = new User
                {
                    Username = kh.TenDangNhap,
                    FullName = kh.Ten,
                    Email = kh.Email,
                    PhoneNumber = kh.SDT,
                    Address = kh.DiaChi,
                    Role = "Customer"
                };
                return View(user);
            }
        }
    }
}