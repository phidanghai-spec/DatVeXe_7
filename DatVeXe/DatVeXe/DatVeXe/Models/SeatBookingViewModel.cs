using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace DatVeXe.Models
{
    public class SeatBookingViewModel
    {
        public ChuyenXe ChuyenXe { get; set; }
        public List<SeatInfo> Seats { get; set; }
        public BookingInfo BookingInfo { get; set; }
        public decimal TotalPrice { get; set; }
        public List<string> SelectedSeats { get; set; }

        public SeatBookingViewModel()
        {
            Seats = new List<SeatInfo>();
            BookingInfo = new BookingInfo();
            SelectedSeats = new List<string>();
        }
    }

    public class SeatInfo
    {
        public string SeatNumber { get; set; }
        public SeatStatus Status { get; set; }
        public SeatType Type { get; set; }
        public decimal Price { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public bool IsAisle { get; set; }
    }

    public enum SeatStatus
    {
        Available,
        Booked,
        Selected,
        Maintenance
    }

    public enum SeatType
    {
        Regular,
        VIP,
        Sleeper
    }

    public class BookingInfo
    {
        [Required(ErrorMessage = "Họ tên là bắt buộc")]
        [StringLength(100, ErrorMessage = "Họ tên không được vượt quá 100 ký tự")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Số điện thoại là bắt buộc")]
        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "Email là bắt buộc")]
        [EmailAddress(ErrorMessage = "Email không hợp lệ")]
        public string Email { get; set; }

        public string Note { get; set; }
        public string PickupPoint { get; set; }
        public string DropoffPoint { get; set; }
    }
}
