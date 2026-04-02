using System;
using System.Collections.Generic;

namespace DatVeXe.Models
{
    // ViewModel cho báo cáo vé
    public class BaoCaoVeViewModel
    {
        public string Tuyen { get; set; }
        public DateTime? NgayDi { get; set; }
        public int SoLuongVe { get; set; }
    }

    // ViewModel cho báo cáo doanh thu
    public class BaoCaoDoanhThuViewModel
    {
        public string NgayThang { get; set; } // Để lưu cả "MM/yyyy" hoặc "dd/MM/yyyy"
        public decimal TongDoanhThu { get; set; }
        public int SoChuyen { get; set; }
        public decimal TrungBinhChuyen { get; set; }
    }

    // ViewModel cho danh sách vé ngày
    public class DanhSachVeNgayViewModel
    {
        public string MaVe { get; set; }
        public string TenKhachHang { get; set; }
        public string SDT { get; set; }
        public string SoGhe { get; set; }
        public string TuyenXe { get; set; }
        public Nullable<System.TimeSpan> GioKhoiHanh { get; set; }
        public decimal GiaVe { get; set; }
        public string TrangThai { get; set; }
    }
} 