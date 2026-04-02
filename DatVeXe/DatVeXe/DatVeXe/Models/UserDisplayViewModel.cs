using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace DatVeXe.Models
{
    public class UserDisplayViewModel
    {
        // ID chung cho cả KhachHang (MaKH) và NhanVien (MaNV)
        public string Id { get; set; }

        [Display(Name = "Họ Tên")]
        public string Ten { get; set; }

        [Display(Name = "Số Điện Thoại")]
        public string SDT { get; set; }

        [Display(Name = "Email")]
        public string Email { get; set; }

        [Display(Name = "Tên Đăng Nhập")]
        public string TenDangNhap { get; set; }

        [Display(Name = "Vai Trò")]
        public string Role { get; set; } // "Khách hàng" hoặc "Nhân viên"

        [Display(Name = "Địa Chỉ")] // Chỉ có ở Khách hàng
        public string DiaChi { get; set; }

        [Display(Name = "Chức Vụ")] // Chỉ có ở Nhân viên
        public string ChucVu { get; set; }
    }
}