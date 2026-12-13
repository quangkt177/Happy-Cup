# EZ Coffee

Website đặt cà phê tiếng Việt trên **ASP.NET Core MVC (.NET 8)**, Entity Framework Core, SQL Server, **Tailwind CSS** và **SignalR Hub**. Giao diện theo bảng màu và typography trong `Design.md`, hỗ trợ desktop và điện thoại: đỏ thương hiệu `#BB2731`, CTA xanh `#0071FE`, accent `#FF7272`, nền `#F9F9F6`, mặt thẻ trắng và chữ đen.

## Chức năng

- Trang chủ, thực đơn, tìm kiếm, lọc danh mục/khoảng giá, sắp xếp và chi tiết món.
- Chọn kích cỡ, topping, đường/đá; giỏ hàng cho tài khoản và khách vãng lai.
- Đặt nhận tại quầy hoặc giao hàng; mã giảm giá, tiền mặt và tích hợp VNPay.
- Đăng ký/đăng nhập, hồ sơ, địa chỉ, lịch sử đơn, đánh giá sau khi hoàn thành.
- Trang quản trị danh mục, sản phẩm/size, topping, ưu đãi, nhân sự, cấu hình và thống kê.
- Nhân viên xử lý đơn, phân công shipper; shipper nhận/giao hàng và xác nhận COD.
- Hub `/hubs/orders`: thông báo đơn mới, trạng thái xử lý, phân công và thanh toán sau khi dữ liệu được commit.

Các màn hình MVC cũ vẫn dùng Bootstrap cục bộ. Tailwind 3.4.17 dùng tiền tố `tw-`, tắt Preflight để tránh xung đột và cung cấp giao diện chung; đây là quá trình tích hợp Tailwind, không phải chuyển toàn bộ markup sang utility classes. CSS và SignalR client được biên dịch/sao chép vào `wwwroot`, không dùng Tailwind CDN lúc chạy.

## Yêu cầu

- .NET SDK 8 trở lên có hỗ trợ target `net8.0` và ASP.NET Core Runtime 8.
- Node.js 20 trở lên, npm.
- SQL Server đang chạy, tài khoản có quyền truy cập database; khởi tạo database mới cần quyền tạo database/schema.
- Internet cho lần tải NuGet/npm đầu tiên. Bootstrap Icons và Chart.js trên một số trang vẫn là tài nguyên ngoài. Roboto được phục vụ cục bộ, không cần Google Fonts.

## Chạy trên PowerShell

Chạy từ thư mục gốc repository:

```powershell
npm ci
npm run build
dotnet restore "Happy Cup/Happy Cup.csproj"

# Thay bằng SQL Server và cơ chế xác thực của bạn.
$env:ConnectionStrings__DefaultConnectionString = 'Server=localhost;Database=CoffeeGoDB;Trusted_Connection=True;TrustServerCertificate=True;'
```

Nếu đã có database CoffeeGoDB tương thích với mapping trong `Repositories/CoffeeGoDbContext.cs`, có thể chạy ứng dụng ngay. Với **database mới, chưa có bảng**, chạy lệnh khởi tạo tường minh:

Thư mục `database/coffeedb.sql` (nếu dùng bản dump đã cung cấp) chứa schema SQL Server và các check constraint. Trước khi import bằng SSMS/sqlcmd, sửa đường dẫn MDF/LDF `D:\Microsoft SQL Server\...` trong đầu file thành đường dẫn máy của bạn, hoặc tạo database thủ công rồi chỉ chạy phần schema phù hợp. Không import đè database đang có dữ liệu. CLI bên dưới tạo schema từ EF mapping, không tự bổ sung mọi check constraint riêng của bản dump.

```powershell
# Không có tài khoản/mật khẩu quản trị mặc định.
# Hai biến Bootstrap là tùy chọn: chỉ đặt nếu cần tạo quản trị viên ban đầu.
$env:Bootstrap__AdminEmail = 'admin@example.com'
$env:Bootstrap__AdminPassword = '<mat-khau-rieng-tu-12-ky-tu>'
dotnet run --project "Happy Cup/Happy Cup.csproj" -- --initialize-database
Remove-Item Env:Bootstrap__AdminPassword
Remove-Item Env:Bootstrap__AdminEmail

dotnet run --project "Happy Cup/Happy Cup.csproj" --launch-profile http
```

Mở [http://localhost:5217](http://localhost:5217). Để chạy HTTPS:

```powershell
dotnet dev-certs https --trust
dotnet run --project "Happy Cup/Happy Cup.csproj" --launch-profile https
```

Nếu chạy bằng Visual Studio, chọn `Happy Cup` làm Startup Project và profile `http` hoặc `https`. Trước khi build/chạy lại từ một terminal hoặc IDE khác, dừng bản đang chạy bằng `Ctrl+C` hoặc `Shift+F5`. Lỗi `MSB3021`/`MSB3027` kèm “file is locked by Happy Cup” là do tiến trình cũ giữ DLL; dừng đúng tiến trình đó rồi chạy lại, không cần sửa `Program.cs` hoặc xóa database.

Trong môi trường `Development`, Razor runtime compilation được bật để `.cshtml` cập nhật khi tải lại trang, tránh HTML đã biên dịch cũ dùng chung CSS mới. Production vẫn dùng View biên dịch lúc build. Khi thay đổi `Program.cs`, dependency hoặc C#, cần dừng/chạy lại ứng dụng. Razor runtime compilation của .NET 8 không dùng đồng thời với Hot Reload; nếu chuyển lên .NET 10, chuyển sang Hot Reload theo hướng dẫn Microsoft.

Lệnh khởi tạo dùng `EnsureCreated`, bổ sung bốn vai trò `ADMIN`, `STAFF`, `SHIPPER`, `CUSTOMER`, và tạo tám món mẫu với ba size nếu bảng sản phẩm trống. Không tạo ưu đãi giả. Không đổi mật khẩu hoặc nâng quyền tài khoản có sẵn. Lệnh này **không nâng cấp schema database cũ**; repository chưa có EF migrations. Không chạy trên database có bảng không tương thích; cần lập migration/SQL nâng cấp riêng.

Người dùng tự đăng ký nhận quyền `CUSTOMER`. Đăng nhập quản trị để tạo tài khoản nhân viên/shipper. Nếu bỏ hai biến Bootstrap, lệnh chỉ khởi tạo dữ liệu cửa hàng, không tạo quản trị viên.

## Phát triển và kiểm tra

```powershell
npm run watch:css
# Một terminal khác:
dotnet watch --project "Happy Cup/Happy Cup.csproj"

# Kiểm tra trước khi bàn giao:
npm run build
dotnet build "Happy Cup/Happy Cup.csproj"
dotnet test tests/EzCoffee.Tests/EzCoffee.Tests.csproj
```

Sau khi sửa Razor hoặc class Tailwind, chạy lại `npm run build:css`, hoặc để lệnh watch chạy. `npm run build:vendor` sao chép SignalR JavaScript từ dependency đã khóa trong `package-lock.json`. Commit cả CSS/client đã sinh để ứng dụng ASP.NET có thể chạy bằng các tài nguyên đã có mà không yêu cầu Node trên máy chủ.

Font Roboto lấy từ `@fontsource/roboto`, có các bộ ký tự Vietnamese, Latin Extended và Latin cho trọng lượng 400/500/600/700/800. `npm run build:vendor` tạo `wwwroot/css/fonts.css`, chép WOFF2 và giấy phép vào `wwwroot/fonts/roboto`. Cả layout khách và quản trị đều tải font cục bộ. Nguồn mã giữ UTF-8 theo `.editorconfig`; không đổi sang ANSI khi lưu Razor/CSS. Màu nền, chữ và trạng thái dùng token trong `site.css`; không ghi đè token thương hiệu bằng bảng màu riêng trong CSS Tailwind.

Các test tự động dùng SQLite trong bộ nhớ để kiểm tra phát sự kiện sau commit, không phát khi rollback, gộp nhiều lần lưu trong một transaction và quyền đọc đơn. SQLite trong test không thay thế SQL Server của ứng dụng. Xem thêm kịch bản kiểm thử nhiều trình duyệt trong [docs/NGHIEP_VU.md](docs/NGHIEP_VU.md).

## Realtime

1. Đăng nhập tài khoản nhân viên trên cửa sổ A, mở `/Staff`.
2. Đăng nhập khách trên cửa sổ ẩn danh B, tạo đơn và mở `/Customer/Orders`.
3. Cửa sổ A nhận thông báo và tự cập nhật danh sách. Xác nhận/pha chế/sẵn sàng: B nhận trạng thái mới.
4. Với giao hàng, phân công shipper; tài khoản shipper nhận thông báo và cập nhật danh sách riêng.
5. Thử tắt/bật mạng: trạng thái kết nối thay đổi, tự kết nối lại và tải dữ liệu hiện tại để bù sự kiện bị lỡ.

Hub yêu cầu cookie đăng nhập. Server tự chọn nhóm vận hành từ vai trò và người nhận từ chủ đơn/shipper trong database; client không có phương thức tự tham gia đơn hoặc nhóm tùy ý. Payload chỉ gồm `orderId`, `orderStatus`, `paymentStatus`.

Trên các trang đơn hàng khách/nhân viên/shipper, client lấy lại phần nội dung trang hiện tại bằng HTTP để cập nhật bảng, nút thao tác và lịch sử đồng bộ với server. Không tự tải đè biểu mẫu đang sửa, hộp thoại đang mở hoặc màn hình có script cần khởi tạo lại; khi đó hiển thị nút tải lại. Các trang khác nhận thông báo mà không bị tải lại. Giỏ hàng cập nhật qua HTTP/AJAX sẵn có, không đồng bộ qua Hub.

Khách vãng lai chưa nhận realtime; xem đơn vừa tạo bằng phiên trình duyệt hiện tại (tối đa 30 đơn, phiên mặc định 60 phút). Không thể đoán mã đơn để xem thông tin người khác. Muốn lịch sử và cập nhật trực tiếp, nên đăng nhập **trước khi đặt**; chưa tự chuyển lịch sử đơn khách vãng lai vào tài khoản.

Triển khai hiện tại dùng một instance. Chạy nhiều instance cần SignalR backplane/Azure SignalR, distributed session/Data Protection và cấu hình proxy WebSocket. Sự kiện chưa có durable outbox/đảm bảo giao nhận; nếu phát sự kiện thất bại, đơn/thanh toán vẫn giữ kết quả commit, server ghi log, khách có thể tải lại để đối soát. Chỉ các thay đổi qua MVC và `SaveChangesAsync` đã cấu hình interceptor được phát; cập nhật database trực tiếp hoặc background job cần publisher riêng.

## VNPay

`appsettings.json` hiện chứa giá trị demo và URL mô phỏng sẵn có trong repository. Không coi đây là cấu hình cổng thanh toán thật. Nhập thông tin do đơn vị thanh toán cấp qua biến môi trường:

```powershell
$env:VnPay__TmnCode = '<merchant-code>'
$env:VnPay__HashSecret = '<secret>'
$env:VnPay__BaseUrl = '<payment-url-do-nha-cung-cap-cap>'
$env:VnPay__ReturnUrl = 'https://your-domain/Payment/VnPayReturn'
```

Return URL: `/Payment/VnPayReturn`; IPN: `/Payment/VnPayIpn`. Callback phải đúng chữ ký và đúng số tiền. Cần cấu hình URL HTTPS truy cập được từ nhà cung cấp và kiểm thử sandbox trước khi vận hành. Thư mục `VNPayServer` là dịch vụ Go mô phỏng riêng, không bắt buộc khi chạy giao diện và luồng tiền mặt.

## Cấu trúc

```text
Happy Cup/              MVC, Views, Hub, Realtime, wwwroot
Models/                 Entity và DTO
Repositories/           EF Core SQL Server, repository
Services/               Nghiệp vụ sản phẩm/giỏ/nhân viên/shipper/thanh toán
frontend/               CSS nguồn Tailwind, script chép vendor
tests/EzCoffee.Tests/    Test transaction realtime và phân quyền
docs/NGHIEP_VU.md        Quy tắc, luồng trạng thái, giới hạn và nghiệm thu
VNPayServer/            Cổng thanh toán mô phỏng Go sẵn có
```

## Phạm vi và các phần cần hoàn thiện trước vận hành thực tế

Đọc [tài liệu nghiệp vụ](docs/NGHIEP_VU.md) để phân biệt chức năng đã có và các chính sách chưa triển khai: tự hủy/hoàn tiền, tồn kho nguyên liệu, phạm vi giao hàng, thông báo SMS/email, khóa cạnh tranh khi nhiều nhân viên thao tác, chống vượt quota voucher và chống tạo đơn/thanh toán trùng khi nhiều request đồng thời. Không có tài khoản demo công khai. Thông tin hotline/địa chỉ trên giao diện kế thừa dữ liệu minh họa, cần thay bằng thông tin cửa hàng thật.

Tài liệu tham khảo: [Tailwind configuration](https://v3.tailwindcss.com/docs/configuration), [SignalR users và groups](https://learn.microsoft.com/aspnet/core/signalr/groups).
