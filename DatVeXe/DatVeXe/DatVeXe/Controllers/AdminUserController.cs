using DatVeXe.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace DatVeXe.Controllers
{
    public class AdminUserController : Controller
    {
        private CNPMEntities3 db = new CNPMEntities3(); // Khởi tạo DbContext của bạn

        // GET: AdminUser
        public ActionResult Index()
        {
            // Lấy tất cả Khách hàng
            var khachHangs = db.KhachHangs.ToList();
            // Lấy tất cả Nhân viên
            var nhanViens = db.NhanViens.ToList();

            // Tạo danh sách UserDisplayViewModel để hiển thị
            var users = new List<UserDisplayViewModel>();

            // Ánh xạ KhachHang vào UserDisplayViewModel
            foreach (var kh in khachHangs)
            {
                users.Add(new UserDisplayViewModel
                {
                    Id = kh.MaKH,
                    Ten = kh.Ten,
                    SDT = kh.SDT,
                    Email = kh.Email,
                    DiaChi = kh.DiaChi,
                    TenDangNhap = kh.TenDangNhap,
                    Role = "Khách hàng"
                });
            }

            // Ánh xạ NhanVien vào UserDisplayViewModel
            foreach (var nv in nhanViens)
            {
                users.Add(new UserDisplayViewModel
                {
                    Id = nv.MaNV,
                    Ten = nv.Ten,
                    SDT = nv.SDT,
                    Email = nv.Email,
                    ChucVu = nv.ChucVu,
                    TenDangNhap = nv.TenDangNhap,
                    Role = "Nhân viên"
                });
            }

            return View(users.OrderBy(u => u.Ten).ToList()); // Sắp xếp theo tên cho dễ nhìn
        }

        // GET: AdminUser/Create
        public ActionResult Create()
        {
            // Truyền danh sách các chức vụ cho Nhân viên nếu cần
            ViewBag.ChucVuList = new SelectList(new List<string> { "Quản lý", "Nhân viên bán vé", "Lái xe", "Phụ xe" }); // Hoặc lấy từ database nếu có bảng ChucVu

            // ViewModel User dùng chung cho form thêm mới
            return View(new User());
        }

        // POST: AdminUser/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User newUser, string selectedRole)
        {
            if (ModelState.IsValid)
            {
                // Kiểm tra xem tên đăng nhập đã tồn tại chưa
                if (db.KhachHangs.Any(kh => kh.TenDangNhap == newUser.Username) ||
                    db.NhanViens.Any(nv => nv.TenDangNhap == newUser.Username))
                {
                    ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại.");
                    // Cần load lại ViewBag.ChucVuList nếu có lỗi để hiển thị lại form
                    ViewBag.ChucVuList = new SelectList(new List<string> { "Quản lý", "Nhân viên bán vé", "Lái xe", "Phụ xe" }, selectedRole);
                    return View(newUser);
                }

                if (selectedRole == "KhachHang")
                {
                    var khachHang = new KhachHang
                    {
                        MaKH = "KH" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper(), // Tạo mã KH duy nhất
                        Ten = newUser.FullName,
                        SDT = newUser.PhoneNumber,
                        Email = newUser.Email,
                        DiaChi = newUser.Address,
                        TenDangNhap = newUser.Username,
                        MatKhau = newUser.Password // Lưu ý: Nên mã hóa mật khẩu trước khi lưu vào DB
                    };
                    db.KhachHangs.Add(khachHang);
                }
                else if (selectedRole == "NhanVien")
                {
                    var nhanVien = new NhanVien
                    {
                        MaNV = "NV" + Guid.NewGuid().ToString().Substring(0, 6).ToUpper(), // Tạo mã NV duy nhất
                        Ten = newUser.FullName,
                        SDT = newUser.PhoneNumber,
                        Email = newUser.Email,
                        ChucVu = newUser.Role, // Chức vụ được chọn từ form (trong trường Role của User ViewModel)
                        TenDangNhap = newUser.Username,
                        MatKhau = newUser.Password // Lưu ý: Nên mã hóa mật khẩu trước khi lưu vào DB
                    };
                    db.NhanViens.Add(nhanVien);
                }
                else
                {
                    ModelState.AddModelError("", "Vui lòng chọn vai trò hợp lệ.");
                    ViewBag.ChucVuList = new SelectList(new List<string> { "Quản lý", "Nhân viên bán vé", "Lái xe", "Phụ xe" }, selectedRole);
                    return View(newUser);
                }

                db.SaveChanges();
                TempData["SuccessMessage"] = "Tài khoản đã được thêm thành công!";
                return RedirectToAction("Index"); // Chuyển hướng về trang danh sách
            }

            // Nếu model không hợp lệ, hiển thị lại form với lỗi
            ViewBag.ChucVuList = new SelectList(new List<string> { "Quản lý", "Nhân viên bán vé", "Lái xe", "Phụ xe" }, selectedRole);
            return View(newUser);
        }

        // POST: AdminUser/Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(string id, string role)
        {
            if (role == "Khách hàng")
            {
                var khachHang = db.KhachHangs.Find(id);
                if (khachHang != null)
                {
                    // Kiểm tra xem khách hàng có liên quan đến Vé không
                    // Nếu có, bạn cần xử lý các Vé liên quan trước khi xóa khách hàng
                    // Ví dụ: xóa các vé liên quan, hoặc đặt MaKH của vé thành NULL nếu có thể
                    if (khachHang.Ves.Any())
                    {
                        // Đây là một ví dụ đơn giản: nếu có vé, bạn sẽ không xóa
                        // Trong thực tế, bạn có thể xóa các bản ghi liên quan hoặc cập nhật chúng
                        TempData["ErrorMessage"] = "Không thể xóa khách hàng vì có các đặt vé liên quan.";
                        return RedirectToAction("Index");
                    }

                    db.KhachHangs.Remove(khachHang);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Khách hàng đã được xóa thành công.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy khách hàng để xóa.";
                }
            }
            else if (role == "Nhân viên")
            {
                var nhanVien = db.NhanViens.Find(id);
                if (nhanVien != null)
                {
                    // Tương tự, kiểm tra xem nhân viên có liên quan đến Vé không (MaNV trong Vé)
                    if (nhanVien.Ves.Any())
                    {
                        TempData["ErrorMessage"] = "Không thể xóa nhân viên vì có các đặt vé liên quan.";
                        return RedirectToAction("Index");
                    }

                    db.NhanViens.Remove(nhanVien);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Nhân viên đã được xóa thành công.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Không tìm thấy nhân viên để xóa.";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Loại tài khoản không hợp lệ.";
            }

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