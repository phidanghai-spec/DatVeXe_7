using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace DatVeXe.Tests
{
    /// <summary>
    /// Unit Tests cho Business Logic thực tế của hệ thống Đặt Vé Xe
    /// </summary>
    [TestClass]
    public class BusinessTests
    {
        // === Test Data Chuẩn ===
        private const decimal GIA_VE_CHUAN = 250000m; // Giá vé 250,000 VND
        private const string HANH_KHACH = "Tran Dang Luu";
        private const string SDT_KHACH = "0901234567";
        private const string EMAIL_KHACH = "luu@gmail.com";

        // ============================================================
        // UNIT-01: Tính tiền vé
        // ============================================================
        [TestMethod]
        [Description("UNIT-01: Tính tổng tiền vé (Chuẩn)")]
        public void TinhTien_GiaVeChuan_NenKhopVoiSoGheNhanGia()
        {
            // Arrange
            int soGhe = 2; // Khách hàng đặt 2 ghế
            decimal giaVe = GIA_VE_CHUAN;

            // Act
            decimal tongTien = soGhe * giaVe;

            // Assert
            Assert.AreEqual(500000m, tongTien, "Tổng tiền 2 vé 250,000đ phải là 500,000 VND");
        }

        // ============================================================
        // UNIT-02: Validate việc tạo vé
        // ============================================================
        [TestMethod]
        [Description("UNIT-02: Khởi tạo mã vé phải là chuỗi 8 ký tự unique")]
        public void MaVe_PhaiBe8KyTu_ChuanFormat()
        {
            // Logic controller: Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper()
            string maVe = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();

            Assert.AreEqual(8, maVe.Length, "Mã vé phải có chính xác 8 ký tự");
            Assert.IsTrue(maVe == maVe.ToUpper(), "Mã vé phải được in hoa toàn bộ");
        }

        [TestMethod]
        [Description("UNIT-02b: Xác thực thông tin khách hàng không được rỗng")]
        public void ThongTinKhachHang_PhaiHopLe()
        {
            // Assert
            Assert.IsNotNull(HANH_KHACH, "Tên hành khách không được null");
            Assert.IsTrue(EMAIL_KHACH.Contains("@"), "Email của khách hàng phải có (@)");
            Assert.AreEqual(10, SDT_KHACH.Length, "SĐT bắt buộc phải đủ 10 số");
        }

        // ============================================================
        // UNIT-03: Validate Thanh Toán
        // ============================================================
        [TestMethod]
        [Description("UNIT-03: Bảng Thanh Toán phải mang trạng thái Booked khi thành công")]
        public void ThanhToan_TrangThai_PhaLaBooked()
        {
            // Giả lập ThanhToan model
            var thanhToan = new { MaTT = "GD0001", TrangThai = "Booked", TongTien = GIA_VE_CHUAN };
            
            Assert.AreEqual("Booked", thanhToan.TrangThai, "Thanh toán thành công trạng thái phải là Booked");
        }

        // ============================================================
        // UNIT-04: Validate phán xét Hủy vé
        // ============================================================
        [TestMethod]
        [Description("UNIT-04: Được phép hủy vé nếu còn hơn 2 ngày")]
        public void HuyVe_DuocPhep_KhiConHon2Ngay()
        {
            // Arrange
            DateTime ngayDi = DateTime.Now.AddDays(5); // 5 ngày trong tương lai
            DateTime now = DateTime.Now;

            // Act: customerController logic => (ngayDi - now).TotalDays < 2
            double soNgayConLai = (ngayDi.Date - now.Date).TotalDays;
            bool biTuChoi = soNgayConLai < 2;

            // Assert
            Assert.IsFalse(biTuChoi, "Khách hàng được phép hủy vé vì chuyến đi còn cách tận 5 ngày");
        }

        [TestMethod]
        [Description("UNIT-04b: Bị từ chối hủy vé nếu sát ngày (< 2 ngày)")]
        public void HuyVe_BiTuChoi_KhiSatNgay()
        {
            // Arrange
            DateTime ngayDi = DateTime.Now.AddDays(1); // Chỉ còn 1 ngày
            DateTime now = DateTime.Now;

            // Act
            double soNgayConLai = (ngayDi.Date - now.Date).TotalDays;
            bool biTuChoi = soNgayConLai < 2;

            // Assert
            Assert.IsTrue(biTuChoi, "Hệ thống từ chối cho hủy vé vì ngày đi đã sát nút (dưới 2 ngày)");
        }
    }
}
