# TH Coffee and Tea - Ứng dụng Windows Forms

Ứng dụng desktop (C#, .NET 8, Windows Forms) dùng CSDL `THCoffeeTea` của nhóm.
Toàn bộ nghiệp vụ gọi qua stored procedure và view có sẵn trong `03_view_ham_thu_tuc.sql`.

## Chức năng
- **Bán hàng**: tạo đơn (tại quán / mang về / giao hàng), chọn bàn, khách thành viên, thêm món với size, đường, đá, tối đa 3 topping, voucher, thanh toán, hủy đơn có lý do.
- **Pha chế**: danh sách đơn chờ, chuyển trạng thái Chờ pha chế → Đang pha → Đã pha xong → Đã giao khách.
- **Kho** (4 form con):
  - *Nguyên liệu*: thêm, sửa, xóa; dòng sắp hết tô đỏ nhạt theo `vw_TonKho`. Tồn kho chỉ đổi qua phiếu nhập / xuất.
  - *Nhà cung cấp*: thêm, sửa, xóa danh mục.
  - *Nhập kho*: master-detail, tạo đầu phiếu (`sp_TaoPhieuNhap`) rồi thêm từng dòng nguyên liệu (`sp_ThemChiTietPhieuNhap`), kèm lịch sử phiếu.
  - *Xuất kho*: cấu trúc giống nhập kho, không cho xuất vượt tồn (`sp_TaoPhieuXuat`, `sp_ThemChiTietPhieuXuat`).
- **Báo cáo**: doanh thu theo ngày và theo phương thức thanh toán trong khoảng ngày.

## Cài đặt
1. Chạy lần lượt trong SSMS: `01_cau_truc_csdl.sql`, `02_du_lieu_mau.sql`, `03_view_ham_thu_tuc.sql`.
2. Cài **.NET 8 SDK** và Visual Studio 2022 (workload ".NET desktop development").
3. Sửa chuỗi kết nối trong `Db.cs` (mặc định `Server=.\SQLEXPRESS`), hoặc đặt biến môi trường `THCOFFEE_CONN`.
4. Mở `THCoffeeApp.csproj` bằng Visual Studio rồi nhấn F5, hoặc chạy `dotnet run`.

## Ghi chú
- Mật khẩu trong dữ liệu mẫu chỉ là chuỗi giả nên app chưa có màn hình đăng nhập: chọn nhân viên thao tác ở thanh trên cùng. Chỉ Manager, Cashier, Waiter mới lập đơn được (theo `sp_TaoHoaDon`); chỉ Storekeeper hoặc Manager mới lập được phiếu nhập / xuất.
- Lỗi nghiệp vụ từ `THROW` trong SQL được hiển thị nguyên văn tiếng Việt.
