using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace DatVeXe.Models
{
    // ViewModel hiển thị đơn đặt vé trong danh sách / chi tiết
    public class DonDatVeViewModel
    {
        public string MaVe { get; set; }
        public DateTime? ThoiGianDatVe { get; set; }
        public string SoGhe { get; set; }

        // Thông tin khách hàng
        public string MaKH { get; set; }
        public string TenKhachHang { get; set; }
        public string SDT { get; set; }
        public string Email { get; set; }

        // Thông tin chuyến xe
        public string MaChuyen { get; set; }
        public string TuyenXe { get; set; }   // "Sài Gòn → Đà Lạt"
        public DateTime? NgayDi { get; set; }
        public TimeSpan? GioKhoiHanh { get; set; }
        public decimal GiaVe { get; set; }

        // Thông tin nhân viên phụ trách
        public string MaNV { get; set; }
        public string TenNhanVien { get; set; }

        // Thông tin thanh toán
        public string MaTT { get; set; }
        public string PhuongThucThanhToan { get; set; }
        public string TrangThaiThanhToan { get; set; }
        public DateTime? NgayThanhToan { get; set; }
    }

    // ViewModel dùng cho form Tạo / Sửa vé
    public class TaoDatVeViewModel
    {
        // Dữ liệu nhập
        [Required(ErrorMessage = "Vui lòng chọn khách hàng.")]
        public string MaKH { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn chuyến xe.")]
        public string MaChuyen { get; set; }

        [Required(ErrorMessage = "Vui lòng chọn số ghế.")]
        public string SoGhe { get; set; }

        public string MaNV { get; set; }      // Nhân viên phụ trách (tuỳ chọn)

        // Khi sửa thì có MaVe
        public string MaVe { get; set; }

        // Danh sách cho dropdowns
        public IEnumerable<SelectListItem> DanhSachKhachHang { get; set; }
        public IEnumerable<SelectListItem> DanhSachChuyenXe { get; set; }
        public IEnumerable<SelectListItem> DanhSachNhanVien { get; set; }
        public IEnumerable<string> SoGheTrong { get; set; }  // Các ghế còn trống
    }
}
