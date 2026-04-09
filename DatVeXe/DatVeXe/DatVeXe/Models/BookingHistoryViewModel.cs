using System;
using System.ComponentModel.DataAnnotations;

namespace DatVeXe.Models
{
    public class BookingHistoryViewModel
    {
        [Display(Name = "Mã Vé")]
        public string MaVe { get; set; }

        [Display(Name = "Mã Tuyến")]
        public string MaChuyen { get; set; }

        [Display(Name = "Tuyến Đường")]
        public string TripRoute { get; set; } // e.g., "Sài Gòn → Đà Lạt"

        [Display(Name = "Giờ Khởi Hành")]
        public Nullable<System.TimeSpan> DepartureTime { get; set; }

        [Display(Name = "Số Ghế")]
        public string SeatNumber { get; set; }

        [Display(Name = "Ngày Đặt Vé")]
        [DisplayFormat(DataFormatString = "{0:dd/MM/yyyy HH:mm}", ApplyFormatInEditMode = true)]
        public DateTime? BookingDate { get; set; }

        [Display(Name = "Trạng Thái Thanh Toán")]
        public string PaymentStatus { get; set; }

        [Display(Name = "Giá Vé")]
        [DisplayFormat(DataFormatString = "{0:N0} VNĐ")]
        public decimal? TicketPrice { get; set; }
    }
}