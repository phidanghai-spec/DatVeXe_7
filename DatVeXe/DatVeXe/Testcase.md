No.	Test Requirement ID	Test Case ID	Test Objective	Pre-conditions	Step #	Step Action	Test Data	Expected Result	Notes
INT-01A	Đặt vé - Chọn ghế và giữ (hold)	INT-01A	Người dùng tìm chuyến, chọn ghế và giữ ghế thành công	User đã đăng nhập; chuyến có ghế trống	1	Tìm chuyến phù hợp và mở chi tiết	Điểm đi, Điểm đến, Ngày	Hiển thị chuyến có ghế trống	
                    2	Chọn ghế trên bản đồ và gửi request hold	Chọn ghế 1	Ghế chuyển trạng thái Held cho user	
                    3	Kiểm tra trạng thái ghế và tạo provisional booking	—	Booking provisional created, seat held	
                                    
INT-01B	Đặt vé - Thanh toán VNPay (hoàn tất)	INT-01B	Hoàn tất thanh toán VNPay và xác nhận booking thành Paid, vé tạo và email gửi	User đã hold ghế; provisional booking tồn tại	1	Khởi tạo payment order và redirect VNPay	Provisional booking ID	Redirect tới cổng VNPay	
                    2	Simulate VNPay success callback/return	VNPay callback success	Payment success; booking -> Paid; ticket created; email gửi	
                                    
INT-02	Đặt vé + Thanh toán thất bại (lỗi VNPay)	INT-02	Hệ thống xử lý thất bại thanh toán an toàn, ghế được giải phóng	Người dùng đã đăng nhập; chuyến có ghế	1	Tạo đơn đặt và chuyển hướng tới VNPay	—	Đơn đặt được tạo; chuyển hướng tới VNPay	
                    2	Mô phỏng lỗi/timeout VNPay	Callback thanh toán thất bại	Trạng thái đặt vé = Thất bại/Đang chờ; ghế được giải phóng sau timeout	
                                    
INT-03	Giữ ghế hết hạn tự động	INT-03	Hold timeout phải release ghế và cancel booking nếu chưa thanh toán	User held seat	1	Hold ghế (15 phút)	—	Seat status = Held	
                    2	Chờ quá 15 phút hoặc simulate expiry job	—	Seat returns to Available, booking auto-cancel	
                                    
INT-04	Concurrency chọn ghế trùng	INT-04	Không được double-book; ưu tiên người hold trước	2 user đăng nhập; 1 chuyến 1 ghế	1	User A hold ghế	—	User A success hold	
                    2	User B cố chọn cùng ghế gần cùng thời điểm	—	User B nhận lỗi ghế không khả dụng	
                                    
INT-05	Thanh toán thẻ (3DS)	INT-05	Hoàn tất luồng 3DS và callback, thanh toán thành công	Thẻ hỗ trợ 3DS	1	Tạo order và chuyển hướng tới cổng 3DS của ngân hàng	—	Chuyển hướng tới thử thách 3DS	
                    2	Hoàn tất thử thách 3DS	3DS thành công	Thanh toán được xác nhận; vé được tạo	
                                    
INT-06	Thanh toán tiền mặt + OTP	INT-06	OTP xác thực thanh toán tiền mặt và tạo vé	Chọn phương thức thanh toán là tiền mặt	1	Chọn tiền mặt và gửi yêu cầu OTP	SĐT người dùng	OTP được gửi	
                    2	Nhập OTP hợp lệ	OTP đúng	Thanh toán được chấp nhận; vé được tạo	
                                    
INT-07	Hủy vé bởi người dùng (trước 2 giờ)	INT-07	Hủy vé và hoàn trả 80%	Vé đã được thanh toán; còn >2 giờ trước giờ khởi hành	1	Người dùng gửi yêu cầu hủy	Mã vé	Yêu cầu được chấp nhận	
                    2	Hệ thống xử lý hoàn 80%	—	Bản ghi hoàn tiền được tạo; trạng thái = Đã huỷ	
                                    
INT-08	Hủy chuyến (Admin)	INT-08	Admin hủy chuyến và hoàn tiền 100% cho tất cả vé	Admin có quyền; chuyến có vé đã thanh toán	1	Admin hủy chuyến	Mã chuyến	Trạng thái chuyến = Đã huỷ	
                    2	Hệ thống khởi tạo hoàn tiền 100% cho tất cả vé	—	Tất cả vé = Đã huỷ; bản ghi hoàn tiền được tạo	
                                    
INT-09	Đặt vé khi chuyến sắp đầy (biên)	INT-09	Không bị overbooking khi 2 người cùng đặt ghế cuối	Chuyến còn 1 ghế	1	Người A gửi yêu cầu đặt	—	Có thể thành công	
                    2	Người B gửi yêu cầu gần như đồng thời	—	Một người thành công; người còn lại thất bại với thông báo 'Hết ghế'	
                                    
INT-10	Tạo chuyến (Admin) → Người dùng đặt vé ngay sau	INT-10	Chuyến khi publish phải hiển thị cho người dùng và có thể đặt vé	Admin đã tạo chuyến	1	Admin tạo/publish chuyến	Dữ liệu chuyến	Chuyến hiển thị cho người dùng	
                    2	Người dùng tìm và đặt chuyến mới	—	Đặt vé thành công	
                                    
INT-11	Thay đổi chuyến khi đã có vé (không cho sửa date)	INT-11	Chặn sửa date nếu có vé	Trip có vé Paid	1	Admin thử sửa date/giờ	Trip ID, new date	Validation error; không cho phép	
                                    
INT-12	Reset mật khẩu (Admin → User)	INT-12	Admin gửi token reset; người dùng đổi mật khẩu thành công	Admin thực hiện reset	1	Admin tạo token reset và gửi email	Email người dùng	Email có token (hợp lệ 24h)	
                    2	Người dùng đổi mật khẩu bằng token	Token, mật khẩu mới	Mật khẩu đã đổi; đăng nhập bằng mật khẩu mới được	
                                    
INT-13	Chia sẻ vé → Mở link (hợp lệ + hết hạn)	INT-13	Link chia sẻ xem được trước hạn và hết hạn sau 7 ngày	Vé tồn tại	1	Tạo link chia sẻ và gửi	Mã vé	Link đã gửi	
                    2	Mở link trước khi hết hạn	—	Có thể xem vé	
                    3	Mở link sau 7 ngày	—	Link đã hết hạn	
                                    
INT-14	In vé (PDF) và quét QR tại ga	INT-14	PDF chứa mã QR và nhân viên quét thành công	Vé đã thanh toán và PDF đã tạo	1	Người dùng tải PDF vé	Mã vé	PDF chứa mã QR và thông tin	
                    2	Nhân viên quét QR tại cổng	Dữ liệu QR	QR hợp lệ -> đánh dấu đã sử dụng	
                                    
INT-15	Áp dụng coupon/khuyến mãi vào đặt vé	INT-15	Coupon giảm đúng khi hợp lệ; bị từ chối nếu hết hạn/ vượt giới hạn sử dụng	Có coupon	1	Áp coupon hợp lệ khi thanh toán	Mã coupon	Giảm giá được áp dụng	
                    2	Áp coupon hết hạn/đã vượt dùng	Mã coupon	Coupon bị từ chối kèm thông báo	
                                    
INT-16	Báo cáo doanh thu phản ánh giao dịch thực tế	INT-16	Số liệu báo cáo khớp với dữ liệu giao dịch	Có lịch sử giao dịch/thanh toán	1	Chạy báo cáo hàng ngày/hàng tháng	Khoảng ngày	Số liệu khớp với tổng hợp trong DB	
                                    
INT-17	Webhook VNPay xử lý callback trùng lặp	INT-17	Xử lý callback trùng lặp một cách idempotent; không tạo duplicate	Đơn đặt (order) đã được tạo	1	Gửi callback VNPay trùng lặp	Cùng order nhiều callback	Hệ thống xử lý trùng lặp; chỉ một giao dịch thành công được xử lý	
                                    
INT-18	Vô hiệu hoá người dùng bởi Admin -> người dùng không thể đăng nhập	INT-18	Người dùng bị vô hiệu hoá không thể đăng nhập; Admin vẫn xem được dữ liệu	Admin đã vô hiệu hoá tài khoản	1	Admin vô hiệu hoá tài khoản	Mã người dùng	Trạng thái tài khoản = Đã vô hiệu hoá	
                    2	Người dùng thử đăng nhập	Thông tin đăng nhập	Không thể đăng nhập	
                    3	Admin xem chi tiết người dùng	Mã người dùng	Admin vẫn xem được lịch sử	
No.	Test Requirement ID	Test Case ID	Test Objective	Pre-conditions	Step #	Step Action	Test Data	Expected Result	Notes
INT-01A	Đặt vé - Chọn ghế và giữ (hold)	INT-01A	Người dùng tìm chuyến, chọn ghế và giữ ghế thành công	User đã đăng nhập; chuyến có ghế trống	1	Tìm chuyến phù hợp và mở chi tiết	Điểm đi, Điểm đến, Ngày	Hiển thị chuyến có ghế trống	
                    2	Chọn ghế trên bản đồ và gửi request hold	Chọn ghế 1	Ghế chuyển trạng thái Held cho user	
                    3	Kiểm tra trạng thái ghế và tạo provisional booking	—	Booking provisional created, seat held	
                                    
INT-01B	Đặt vé - Thanh toán VNPay (hoàn tất)	INT-01B	Hoàn tất thanh toán VNPay và xác nhận booking thành Paid, vé tạo và email gửi	User đã hold ghế; provisional booking tồn tại	1	Khởi tạo payment order và redirect VNPay	Provisional booking ID	Redirect tới cổng VNPay	
                    2	Simulate VNPay success callback/return	VNPay callback success	Payment success; booking -> Paid; ticket created; email gửi	
                                    
INT-02	Đặt vé + Thanh toán thất bại (lỗi VNPay)	INT-02	Hệ thống xử lý thất bại thanh toán an toàn, ghế được giải phóng	Người dùng đã đăng nhập; chuyến có ghế	1	Tạo đơn đặt và chuyển hướng tới VNPay	—	Đơn đặt được tạo; chuyển hướng tới VNPay	
                    2	Mô phỏng lỗi/timeout VNPay	Callback thanh toán thất bại	Trạng thái đặt vé = Thất bại/Đang chờ; ghế được giải phóng sau timeout	
                                    
INT-03	Giữ ghế hết hạn tự động	INT-03	Hold timeout phải release ghế và cancel booking nếu chưa thanh toán	User held seat	1	Hold ghế (15 phút)	—	Seat status = Held	
                    2	Chờ quá 15 phút hoặc simulate expiry job	—	Seat returns to Available, booking auto-cancel	
                                    
INT-04	Concurrency chọn ghế trùng	INT-04	Không được double-book; ưu tiên người hold trước	2 user đăng nhập; 1 chuyến 1 ghế	1	User A hold ghế	—	User A success hold	
                    2	User B cố chọn cùng ghế gần cùng thời điểm	—	User B nhận lỗi ghế không khả dụng	
                                    
INT-05	Thanh toán thẻ (3DS)	INT-05	Hoàn tất luồng 3DS và callback, thanh toán thành công	Thẻ hỗ trợ 3DS	1	Tạo order và chuyển hướng tới cổng 3DS của ngân hàng	—	Chuyển hướng tới thử thách 3DS	
                    2	Hoàn tất thử thách 3DS	3DS thành công	Thanh toán được xác nhận; vé được tạo	
                                    
INT-06	Thanh toán tiền mặt + OTP	INT-06	OTP xác thực thanh toán tiền mặt và tạo vé	Chọn phương thức thanh toán là tiền mặt	1	Chọn tiền mặt và gửi yêu cầu OTP	SĐT người dùng	OTP được gửi	
                    2	Nhập OTP hợp lệ	OTP đúng	Thanh toán được chấp nhận; vé được tạo	
                                    
INT-07	Hủy vé bởi người dùng (trước 2 giờ)	INT-07	Hủy vé và hoàn trả 80%	Vé đã được thanh toán; còn >2 giờ trước giờ khởi hành	1	Người dùng gửi yêu cầu hủy	Mã vé	Yêu cầu được chấp nhận	
                    2	Hệ thống xử lý hoàn 80%	—	Bản ghi hoàn tiền được tạo; trạng thái = Đã huỷ	
                                    
INT-08	Hủy chuyến (Admin)	INT-08	Admin hủy chuyến và hoàn tiền 100% cho tất cả vé	Admin có quyền; chuyến có vé đã thanh toán	1	Admin hủy chuyến	Mã chuyến	Trạng thái chuyến = Đã huỷ	
                    2	Hệ thống khởi tạo hoàn tiền 100% cho tất cả vé	—	Tất cả vé = Đã huỷ; bản ghi hoàn tiền được tạo	
                                    
INT-09	Đặt vé khi chuyến sắp đầy (biên)	INT-09	Không bị overbooking khi 2 người cùng đặt ghế cuối	Chuyến còn 1 ghế	1	Người A gửi yêu cầu đặt	—	Có thể thành công	
                    2	Người B gửi yêu cầu gần như đồng thời	—	Một người thành công; người còn lại thất bại với thông báo 'Hết ghế'	
                                    
INT-10	Tạo chuyến (Admin) → Người dùng đặt vé ngay sau	INT-10	Chuyến khi publish phải hiển thị cho người dùng và có thể đặt vé	Admin đã tạo chuyến	1	Admin tạo/publish chuyến	Dữ liệu chuyến	Chuyến hiển thị cho người dùng	
                    2	Người dùng tìm và đặt chuyến mới	—	Đặt vé thành công	
                                    
INT-11	Thay đổi chuyến khi đã có vé (không cho sửa date)	INT-11	Chặn sửa date nếu có vé	Trip có vé Paid	1	Admin thử sửa date/giờ	Trip ID, new date	Validation error; không cho phép	
                                    
INT-12	Reset mật khẩu (Admin → User)	INT-12	Admin gửi token reset; người dùng đổi mật khẩu thành công	Admin thực hiện reset	1	Admin tạo token reset và gửi email	Email người dùng	Email có token (hợp lệ 24h)	
                    2	Người dùng đổi mật khẩu bằng token	Token, mật khẩu mới	Mật khẩu đã đổi; đăng nhập bằng mật khẩu mới được	
                                    
INT-13	Chia sẻ vé → Mở link (hợp lệ + hết hạn)	INT-13	Link chia sẻ xem được trước hạn và hết hạn sau 7 ngày	Vé tồn tại	1	Tạo link chia sẻ và gửi	Mã vé	Link đã gửi	
                    2	Mở link trước khi hết hạn	—	Có thể xem vé	
                    3	Mở link sau 7 ngày	—	Link đã hết hạn	
                                    
INT-14	In vé (PDF) và quét QR tại ga	INT-14	PDF chứa mã QR và nhân viên quét thành công	Vé đã thanh toán và PDF đã tạo	1	Người dùng tải PDF vé	Mã vé	PDF chứa mã QR và thông tin	
                    2	Nhân viên quét QR tại cổng	Dữ liệu QR	QR hợp lệ -> đánh dấu đã sử dụng	
                                    
INT-15	Áp dụng coupon/khuyến mãi vào đặt vé	INT-15	Coupon giảm đúng khi hợp lệ; bị từ chối nếu hết hạn/ vượt giới hạn sử dụng	Có coupon	1	Áp coupon hợp lệ khi thanh toán	Mã coupon	Giảm giá được áp dụng	
                    2	Áp coupon hết hạn/đã vượt dùng	Mã coupon	Coupon bị từ chối kèm thông báo	
                                    
INT-16	Báo cáo doanh thu phản ánh giao dịch thực tế	INT-16	Số liệu báo cáo khớp với dữ liệu giao dịch	Có lịch sử giao dịch/thanh toán	1	Chạy báo cáo hàng ngày/hàng tháng	Khoảng ngày	Số liệu khớp với tổng hợp trong DB	
                                    
INT-17	Webhook VNPay xử lý callback trùng lặp	INT-17	Xử lý callback trùng lặp một cách idempotent; không tạo duplicate	Đơn đặt (order) đã được tạo	1	Gửi callback VNPay trùng lặp	Cùng order nhiều callback	Hệ thống xử lý trùng lặp; chỉ một giao dịch thành công được xử lý	
                                    
INT-18	Vô hiệu hoá người dùng bởi Admin -> người dùng không thể đăng nhập	INT-18	Người dùng bị vô hiệu hoá không thể đăng nhập; Admin vẫn xem được dữ liệu	Admin đã vô hiệu hoá tài khoản	1	Admin vô hiệu hoá tài khoản	Mã người dùng	Trạng thái tài khoản = Đã vô hiệu hoá	
                    2	Người dùng thử đăng nhập	Thông tin đăng nhập	Không thể đăng nhập	
                    3	Admin xem chi tiết người dùng	Mã người dùng	Admin vẫn xem được lịch sử	
