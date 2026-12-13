# Nghiệp vụ EZ Coffee

## Vai trò và quyền

| Vai trò | Nghiệp vụ | Nhận realtime |
| --- | --- | --- |
| Khách vãng lai | Duyệt món, giỏ riêng theo cookie, đặt hàng, xem đơn vừa tạo theo session | Chưa hỗ trợ |
| CUSTOMER | Đặt hàng, quản lý hồ sơ/địa chỉ, xem đơn của mình, đánh giá món đã hoàn thành | Đơn của chính mình |
| STAFF | Tiếp nhận, xác nhận, pha chế, sẵn sàng, thu tiền quầy, phân công shipper | Mọi đơn thay đổi |
| SHIPPER | Xem và xử lý chuyến được giao, thu COD, báo thành công/thất bại | Đơn được giao cho mình |
| ADMIN | Quản trị thực đơn, giá/size, topping, ưu đãi, người dùng, cấu hình và thống kê | Mọi đơn thay đổi |

Hub không cung cấp lệnh thay trạng thái. Mọi thao tác nghiệp vụ đi qua controller/service có kiểm tra quyền và trạng thái; Hub chỉ thông báo kết quả đã lưu. Quyền `ADMIN` không tự thay thế `STAFF` ở controller yêu cầu riêng vai trò STAFF.

## Vòng đời đơn

Nhận tại quầy:

```mermaid
stateDiagram-v2
    [*] --> PENDING
    PENDING --> CONFIRMED: Nhân viên xác nhận
    CONFIRMED --> PREPARING: Bắt đầu pha chế
    PREPARING --> READY_FOR_PICKUP: Sẵn sàng
    READY_FOR_PICKUP --> COMPLETED: Giao cho khách và ghi nhận thu tiền nếu cần
```

Giao tận nơi:

```mermaid
stateDiagram-v2
    [*] --> PENDING
    PENDING --> CONFIRMED: Nhân viên xác nhận
    CONFIRMED --> PREPARING: Pha chế
    PREPARING --> READY_FOR_DELIVERY: Sẵn sàng giao
    READY_FOR_DELIVERY --> ASSIGNED: Phân công shipper
    ASSIGNED --> DELIVERING: Shipper bắt đầu giao
    DELIVERING --> COMPLETED: Giao thành công và đã thanh toán
    DELIVERING --> DELIVERY_FAILED: Giao thất bại, ghi lý do
```

- Đơn VNPay phải có `PaymentStatus = PAID` trước khi nhân viên xác nhận.
- Nhận tại quầy dùng `CASH_COUNTER` hoặc `VNPAY`; giao hàng dùng `COD` hoặc `VNPAY`.
- Trạng thái thanh toán tách khỏi trạng thái pha chế/giao hàng. Xác nhận COD là thao tác riêng; không đánh dấu giao thành công trước khi đủ điều kiện thanh toán.
- Lịch sử trạng thái ghi trạng thái cũ/mới, người thay đổi, thời điểm và ghi chú.
- Chưa có nhánh tự hủy, sửa đơn sau đặt, hoàn tiền, giao lại hoặc đổi shipper sau phân công. Cần quy trình bổ sung, không tự suy diễn từ trạng thái thất bại.

## Sản phẩm và giá

- Danh mục hiển thị hiện giới hạn tên chứa “cà phê”, “coffee” hoặc “espresso”, đồng thời đang hoạt động.
- Giá lấy từ biến thể size; topping cộng trên từng ly, nhân số lượng. Cần tạo ít nhất một size khả dụng cho món bán.
- Giới hạn số lượng một dòng giỏ là 100; tăng/giảm mỗi thao tác một ly, giảm về 0 thì xóa dòng.
- Giá/số tiền phía server là nguồn quyết định, không lấy tổng tiền do trình duyệt gửi.
- Giá, tên món và thông tin topping được chụp lại trong order item để lưu lịch sử.
- Ảnh bị thiếu dùng SVG cục bộ, không lặp vô hạn yêu cầu ảnh lỗi.

## Phí giao hàng và ưu đãi

- Quy tắc hiện có trong `CartDto`: giao hàng 15.000₫ khi tạm tính dưới 99.000₫; từ 99.000₫ miễn phí. Đơn nhận tại quầy luôn phí giao bằng 0 khi tạo đơn.
- Ngưỡng miễn phí dựa trên tạm tính trước giảm giá. Giỏ hàng có thể hiển thị phí ước tính trước khi chọn nhận tại quầy ở checkout.
- Một mã ưu đãi cho mỗi đơn: kiểm tra bật/tắt, thời gian, số lượt còn lại, đơn tối thiểu. Giảm phần trăm có mức giảm tối đa nếu được cấu hình; giảm tiền không vượt tạm tính.
- Trang chủ chỉ hiện mã đang hiệu lực/còn lượt; không hiện mã giả khi database trống. Nút lưu chỉ sao chép mã, chưa áp dụng cho giỏ.
- Khi xác nhận đặt hàng, mã không đủ điều kiện sẽ dừng tạo đơn và hiển thị lỗi, giữ thông tin người nhận, hình thức nhận/thanh toán, mã và ghi chú. Người mua phải kiểm tra hoặc xóa mã rồi xác nhận lại; không âm thầm bỏ giảm giá.
- Chưa có quota theo khách hàng, cộng dồn mã, đặt trước lượt sử dụng hoặc hoàn lượt khi hủy. Kiểm tra/ghi `UsedCount` hiện chưa chống request đồng thời vượt quota; cần atomic update/locking trước chạy tải thực tế.

## Thanh toán và quyền đọc

- VNPay callback Return/IPN cần chữ ký đúng và số tiền khớp đơn; retry chỉ áp dụng cho đơn VNPay mà người gọi có quyền đọc.
- Callback lặp lại khi đơn đã `PAID` không thu tiền lại theo luồng hiện tại. Chưa có bảo đảm exactly-once khi Return và IPN chạy đồng thời; cần idempotency/constraint/locking và kiểm thử cạnh tranh riêng.
- Cập nhật trạng thái đơn không đồng nghĩa hoàn tiền. Giao thất bại với đơn đã thanh toán cần người vận hành xử lý; chưa có API hoàn tiền.
- Khách đăng nhập chỉ đọc đơn của mình. Trang thành công của khách vãng lai yêu cầu phiên đã tạo đơn, không chỉ dựa mã đơn trên URL. Phiên hiện dùng bộ nhớ server, hết hiệu lực khi restart/hết hạn.
- Tăng/giảm/xóa dòng giỏ kiểm tra dòng thuộc tài khoản hoặc cookie giỏ của người gọi trước khi ghi.

## Hợp đồng realtime

| Nội dung | Giá trị |
| --- | --- |
| Endpoint | `/hubs/orders` |
| Xác thực | Cookie, bắt buộc đăng nhập |
| Event | `OrderChanged` |
| Payload | `{ orderId, orderStatus, paymentStatus }` |
| Nhóm vận hành | Chỉ ADMIN/STAFF, server tự thêm khi kết nối |
| Người nhận riêng | UserId của khách và ShipperId hiện được phân công |
| Điểm phát | Filter MVC sau action; EF interceptor chỉ đưa các order đã commit vào danh sách phát |
| Rollback | Không phát các thay đổi trong transaction bị rollback |
| Kết nối lại | Tự kết nối lại, gia nhập nhóm theo quyền hiện tại, tải trang hiện tại để đồng bộ lại |
| Bảo vệ biểu mẫu | Không tự thay nội dung khi có nhập liệu, nút đang được chọn hoặc modal đang mở |
| Độ bền | Best effort, chưa có outbox; database là nguồn sự thật |

Client không tự chọn order/group để subscribe. Event không chứa tên, số điện thoại, địa chỉ, số tiền hay bí mật thanh toán. Danh sách/dòng trạng thái được lấy lại từ trang MVC đã phân quyền, không dùng payload để tự cấp quyền thao tác.

Một event có thể tới hai lần nếu người dùng vừa thuộc nhóm vận hành vừa là chủ đơn; client gộp theo order/trạng thái. Các event liên tiếp được debounce khi tải nội dung. Khi có nhập liệu chưa lưu, bấm nút tải lại sẽ tải lại cả trang và bỏ các nội dung chưa lưu.

Thay đổi không qua MVC hoặc dùng `ExecuteUpdate`, SQL trực tiếp, `SaveChanges` đồng bộ chưa được bắt bởi interceptor bất đồng bộ. Khi thêm job/integration phải gọi publisher sau commit hoặc chuyển sang transactional outbox. Khi triển khai nhiều server cần backplane và session dùng chung.

## Các nghiệp vụ cần chốt thêm

1. Phạm vi và giờ nhận giao hàng, phụ phí theo vùng/khoảng cách, lịch nghỉ và giới hạn thời gian nhận đơn. Giờ mở cửa hiện chỉ là nội dung hiển thị.
2. Hủy/hoàn tiền, thời hạn được sửa đơn, người có quyền duyệt, cách xử lý giao thất bại/COD thiếu.
3. Kho nguyên liệu/topping, giữ tồn khi thanh toán, công thức trừ tồn và xử lý hết món sau khi đã thêm giỏ.
4. Chống đặt lặp do bấm hai lần hoặc retry HTTP; kiểm soát cạnh tranh cho trạng thái đơn, số lượt mã và callback thanh toán.
5. Chuyển giỏ/lịch sử khách vãng lai vào tài khoản; theo dõi realtime cho khách vãng lai bằng token riêng nếu cần.
6. Chi nhánh, ca làm, phân quyền theo cửa hàng, SMS/email và SLA xử lý đơn.
7. Chính sách lưu/xóa dữ liệu khách, điều khoản giao nhận, địa chỉ/hotline thật và sao lưu database.

Các mục này là phần chưa triển khai, không phải tính năng đã hoàn tất. Tài liệu không tự đặt chính sách kinh doanh thay chủ cửa hàng.

## Checklist nghiệm thu thủ công với SQL Server

1. Khởi tạo database trống bằng CLI, chạy lại không tạo trùng sản phẩm; tài khoản admin chỉ tạo khi truyền cấu hình.
2. Đăng ký khách, đăng nhập, tìm kiếm, lọc/sắp xếp, chọn size/topping; kiểm tra giỏ và tổng tiền.
3. Thử sửa/xóa dòng giỏ thuộc người khác: bị từ chối. Thử đọc đơn người khác: không lộ thông tin.
4. Hai trình duyệt khách/nhân viên: tạo đơn, xác nhận, pha chế, sẵn sàng; cả hai thấy dữ liệu mới không cần F5.
5. Nhận tại quầy: thu tiền/giao cho khách; giao hàng: phân công, bắt đầu giao, xác nhận COD, hoàn tất.
6. Tài khoản shipper khác không được xem/xử lý chuyến không thuộc mình; tài khoản khách khác không nhận event đơn.
7. Giao thất bại: lưu lý do, không hiển thị thành công. VNPay chưa trả tiền: nhân viên không xác nhận được.
8. Sandbox thanh toán: chữ ký sai, số tiền sai, thành công, thất bại, callback lặp. Kiểm tra lịch sử và realtime.
9. Mở biểu mẫu có nội dung đang sửa, thay đổi đơn ở cửa sổ khác: hiện thông báo nhưng không xóa nội dung.
10. Ngắt mạng/bật lại: có báo kết nối và tải lại dữ liệu sau reconnect. Không có event khi transaction rollback.
11. Kiểm tra màn hình 375px, tablet, desktop; tab bàn phím, focus, trạng thái giỏ trống/thực đơn trống/database không sẵn sàng.

Test tự động hiện có tập trung transaction realtime và quyền đọc đơn; chưa thay thế các kiểm thử tích hợp SQL Server, VNPay và nhiều trình duyệt ở trên.
