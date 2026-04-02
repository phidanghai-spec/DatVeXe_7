using DatVeXe.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using System.Web.Mvc;

namespace DatVeXe.Controllers
{
    public class TicketController : Controller
    {
        private CNPMEntities3 db = new CNPMEntities3();

        // GET: Ticket/Book?maChuyen=...
        public ActionResult Book(string maChuyen)
        {
            // Kiểm tra đăng nhập
            if (Session["LoggedInUser"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            if (Session["UserRole"]?.ToString() != "Customer")
            {
                return RedirectToAction("Index", "Home");
            }

            var chuyenXe = db.ChuyenXes.Include("TuyenXe").FirstOrDefault(c => c.MaChuyen == maChuyen);
            if (chuyenXe == null || chuyenXe.TuyenXe == null)
            {
                ViewBag.ErrorMessage = "Chuyến xe không tồn tại hoặc dữ liệu không hoàn chỉnh";
                return HttpNotFound();
            }

            // Lấy danh sách vé đã đặt cho chuyến này
            var bookedSeats = db.Ves
                .Where(v => v.MaChuyen == maChuyen)
                .Select(v => v.SoGhe)
                .ToList();

            // Tạo danh sách ghế cho sơ đồ
            var seats = new List<SeatInfo>();
            int totalSeats = chuyenXe.SoLuongGhe ?? 45;
            for (int i = 1; i <= totalSeats; i++)
            {
                seats.Add(new SeatInfo
                {
                    SeatNumber = i.ToString(),
                    Status = bookedSeats.Contains(i.ToString()) ? SeatStatus.Booked : SeatStatus.Available,
                    Type = SeatType.Regular,
                    Price = chuyenXe.Gia ?? 0,
                    Row = (i - 1) / 4,
                    Column = (i - 1) % 4,
                    IsAisle = false
                });
            }

            // Lấy thông tin khách hàng từ session và database
            BookingInfo bookingInfo = new BookingInfo();
            string username = Session["LoggedInUser"].ToString();
            var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
            if (kh != null)
            {
                bookingInfo.FullName = kh.Ten;
                bookingInfo.PhoneNumber = kh.SDT;
                bookingInfo.Email = kh.Email;
                // Lưu MaKH vào session để sử dụng sau này
                Session["MaKH"] = kh.MaKH;
            }

            var viewModel = new SeatBookingViewModel
            {
                ChuyenXe = chuyenXe,
                Seats = seats,
                BookingInfo = bookingInfo
            };
            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Book(SeatBookingViewModel model)
        {
            if (ModelState.IsValid && model.SelectedSeats != null && model.SelectedSeats.Count > 0)
            {
                try
                {
                    var chuyenXe = db.ChuyenXes.FirstOrDefault(c => c.MaChuyen == model.ChuyenXe.MaChuyen);
                    if (chuyenXe == null)
                    {
                        ModelState.AddModelError("", "Không tìm thấy chuyến xe.");
                        return View(model);
                    }

                    // Lấy MaKH từ session
                    string maKH = Session["MaKH"]?.ToString();
                    if (string.IsNullOrEmpty(maKH) && Session["LoggedInUser"] != null)
                    {
                        string username = Session["LoggedInUser"].ToString();
                        var kh = db.KhachHangs.FirstOrDefault(x => x.TenDangNhap == username);
                        if (kh != null)
                        {
                            maKH = kh.MaKH;
                            Session["MaKH"] = maKH;
                        }
                    }

                    if (string.IsNullOrEmpty(maKH))
                    {
                        ModelState.AddModelError("", "Không tìm thấy thông tin khách hàng. Vui lòng đăng nhập lại.");
                        return View(model);
                    }

                    var khachHang = db.KhachHangs.FirstOrDefault(x => x.MaKH == maKH);
                    if (khachHang == null)
                    {
                        ModelState.AddModelError("", "Không tìm thấy thông tin khách hàng.");
                        return View(model);
                    }

                    decimal giaVe = chuyenXe.Gia ?? 0;
                    int soLuong = model.SelectedSeats.Count;
                    decimal tongTien = soLuong * giaVe;

                    // ✅ LƯỚI VÉ NGAY HỌC TẠI ĐÂY, KHÔNG CHỜ FakeVNPayConfirm
                    var maTT = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
                    var thanhToan = new ThanhToan
                    {
                        MaTT = maTT,
                        PhuongThuc = "VNPay",
                        NgayTT = DateTime.Now.Date,
                        TrangThai = "Booked"
                    };

                    try
                    {
                        var prop = thanhToan.GetType().GetProperty("TongTien");
                        if (prop != null) prop.SetValue(thanhToan, tongTien);
                    }
                    catch { }

                    db.ThanhToans.Add(thanhToan);
                    db.SaveChanges();

                    // Tạo Ve cho từng ghế
                    foreach (var seat in model.SelectedSeats)
                    {
                        var ve = new Ve
                        {
                            MaVe = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
                            MaChuyen = model.ChuyenXe.MaChuyen,
                            SoGhe = seat,
                            ThoiGianDatVe = DateTime.Now,
                            MaKH = maKH,
                            MaTT = maTT,
                            HoVaTen = khachHang.Ten ?? "Unknown",
                            MaNV = "NV01"
                        };
                        db.Ves.Add(ve);
                    }
                    db.SaveChanges();

                    // Lưu vào session để hiển thị QR
                    Session["SelectedSeats"] = model.SelectedSeats;
                    Session["MaChuyen"] = model.ChuyenXe.MaChuyen;

                    // Redirect sang trang QR
                    TempData["ThongBao"] = $"✅ Đá lưu {soLuong} vé thành công! Vui lòng xác nhận để hoàn tất.";
                    return RedirectToAction("FakeVNPay", new { tongTien = tongTien });
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"ERROR in Book: {ex.Message}\n{ex.InnerException?.Message}");
                    ModelState.AddModelError("", $"Lỗi: {ex.InnerException?.Message ?? ex.Message}");
                    return View(model);
                }
            }

            ModelState.AddModelError("", "Vui lòng chọn ít nhất một ghế.");
            return View(model);
        }
        // Hiển thị QR giả lập thanh toán
        public ActionResult FakeVNPay(decimal tongTien)
        {
            ViewBag.TongTien = tongTien;
            // Bạn có thể truyền thêm ViewBag.OrderId, ViewBag.Provider, ViewBag.Description, ViewBag.QRUrl nếu muốn động
            return View();
        }

        // Xác nhận đã thanh toán (giả lập)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult FakeVNPayConfirm(string selectedSeatsJson = "", string maChuyen = "")
        {
            // Vé đã được lưu ở Book action, chỉ cần redirect về MyBookings
            TempData["ThongBao"] = "✅ Thanh toán thành công! Vé đã được lưu vào lịch sử.";

            // Clear session
            Session.Remove("SelectedSeats");
            Session.Remove("MaChuyen");

            return RedirectToAction("MyBookings", "Customer");
        }
        //public ActionResult ThanhToanVNPay(decimal tongTien)
        //{
        //    string vnp_TmnCode = "DEMO123";
        //    string vnp_HashSecret = "SECRETKEY";
        //    string vnp_Url = "https://sandbox.vnpayment.vn/paymentv2/vpcpay.html";

        //    string returnUrl = "https://f9fce3c79c10.ngrok-free.app/Ticket/ThongBaoThanhToan";

        //    string orderId = DateTime.Now.Ticks.ToString();

        //    SortedList<string, string> data = new SortedList<string, string>();
        //    data.Add("vnp_Version", "2.1.0");
        //    data.Add("vnp_Command", "pay");
        //    data.Add("vnp_TmnCode", vnp_TmnCode);
        //    data.Add("vnp_Amount", ((long)tongTien * 100).ToString());
        //    data.Add("vnp_CreateDate", DateTime.Now.ToString("yyyyMMddHHmmss"));
        //    data.Add("vnp_CurrCode", "VND");
        //    data.Add("vnp_IpAddr", Request.UserHostAddress);
        //    data.Add("vnp_Locale", "vn");
        //    data.Add("vnp_OrderInfo", "Dat ve xe");
        //    data.Add("vnp_OrderType", "billpayment");
        //    data.Add("vnp_ReturnUrl", returnUrl);
        //    data.Add("vnp_TxnRef", orderId);

        //    string queryString = "";
        //    foreach (var item in data)
        //    {
        //        queryString += item.Key + "=" + item.Value + "&";
        //    }
        //    queryString = queryString.TrimEnd('&');

        //    string rawData = "";
        //    foreach (var item in data)
        //    {
        //        rawData += item.Key + "=" + item.Value + "&";
        //    }
        //    rawData = rawData.TrimEnd('&');

        //    string secureHash = CreateSHA256(vnp_HashSecret + rawData);

        //    string paymentUrl = vnp_Url + "?" + queryString + "&vnp_SecureHashType=SHA256&vnp_SecureHash=" + secureHash;

        //    return Redirect(paymentUrl);
        //}

        //public ActionResult ThanhToanKetQua()
        //{
        //    string responseCode = Request.QueryString["vnp_ResponseCode"];

        //    if (responseCode == "00")
        //    {
        //        var selectedSeats = Session["SelectedSeats"] as List<string>;
        //        var maChuyen = Session["MaChuyen"] as string;

        //        if (selectedSeats != null && maChuyen != null)
        //        {
        //            foreach (var seat in selectedSeats)
        //            {
        //                var ve = new Ve
        //                {
        //                    MaVe = Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper(),
        //                    MaChuyen = maChuyen,
        //                    SoGhe = seat,
        //                    ThoiGianDatVe = DateTime.Now
        //                };
        //                db.Ves.Add(ve);
        //            }
        //            db.SaveChanges();
        //        }

        //        TempData["ThongBao"] = "Thanh toán thành công! Vé đã được xác nhận.";
        //    }
        //    else
        //    {
        //        TempData["ThongBao"] = "Thanh toán thất bại hoặc bị hủy.";
        //    }

        //    return RedirectToAction("ThongBaoThanhToan");
        //}

        public ActionResult ThongBaoThanhToan()
        {
            ViewBag.ThongBao = TempData["ThongBao"];
            return View();
        }

        private string CreateSHA256(string input)
        {
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));
                StringBuilder builder = new StringBuilder();
                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }

        public ActionResult BookingConfirmation(string bookingId)
        {
            ViewBag.BookingId = bookingId;
            return View();
        }

        [HttpPost]
        public JsonResult GetSeatPrice(string seatNumber, string maChuyen)
        {
            var chuyenXe = db.ChuyenXes.FirstOrDefault(c => c.MaChuyen == maChuyen);
            if (chuyenXe == null)
                return Json(new { success = false, message = "Không tìm thấy chuyến xe" });

            // Calculate price based on seat type
            decimal basePrice = chuyenXe.Gia ?? 0;
            decimal seatPrice = basePrice;

            // VIP seats cost 20% more
            if (seatNumber.StartsWith("V"))
                seatPrice = basePrice * 1.2m;

            return Json(new { success = true, price = seatPrice });
        }

        private List<SeatInfo> GenerateSeatLayout(ChuyenXe chuyenXe)
        {
            var seats = new List<SeatInfo>();
            int totalSeats = chuyenXe.SoLuongGhe ?? 45;
            decimal basePrice = chuyenXe.Gia ?? 200000;

            // Generate sample booked seats (in real app, get from database)
            var bookedSeats = new List<string> { "A1", "A3", "B2", "C4", "D1", "E3", "F2" };

            // Standard bus layout: 2-2 configuration
            string[] seatRows = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L" };
            int seatsPerRow = 4;
            int vipRows = 2; // First 2 rows are VIP

            for (int row = 0; row < (totalSeats / seatsPerRow) && row < seatRows.Length; row++)
            {
                for (int col = 1; col <= seatsPerRow; col++)
                {
                    string seatNumber = $"{seatRows[row]}{col}";
                    bool isVip = row < vipRows;

                    seats.Add(new SeatInfo
                    {
                        SeatNumber = seatNumber,
                        Status = bookedSeats.Contains(seatNumber) ? SeatStatus.Booked : SeatStatus.Available,
                        Type = isVip ? SeatType.VIP : SeatType.Regular,
                        Price = isVip ? basePrice * 1.2m : basePrice,
                        Row = row,
                        Column = col,
                        IsAisle = col == 2 || col == 3 // Aisle between seats 2 and 3
                    });
                }
            }

            return seats;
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
