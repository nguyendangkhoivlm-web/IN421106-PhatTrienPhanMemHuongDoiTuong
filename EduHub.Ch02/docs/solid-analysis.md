\# Phân tích vi phạm SOLID trong `ClubManager.cs`



| STT | Vị trí (dòng trong `ClubManager.cs`) | Nguyên lý vi phạm | Mô tả vi phạm \& Hậu quả | Cách đã refactor trong `EduHub.Ch02` |

| :-: | :--- | :---: | :--- | :--- |

| 1 | Dòng 28–117 (toàn class) và dòng 35–64 (`CreateClub`) | \*\*SRP\*\* (Single Responsibility) | `ClubManager` là God Class ôm hết mọi việc: quản lý CLB, thành viên, sự kiện, ghi log, gửi thông báo và in báo cáo. Riêng `CreateClub` làm cùng lúc 4 việc (validate dòng 38–41, lưu dòng 44–45, ghi file dòng 48, gửi tin dòng 52–63). Code dài, khó đọc, sửa một chỗ dễ làm hỏng chỗ khác. | Tách thành các lớp chuyên biệt: `Domain/` (tự validate), `Repositories/` (lưu dữ liệu), `Logging/` (ghi log), `Notifications/` (gửi tin), và 3 service điều phối (`ClubService`, `EventService`, `ReportService`). |

| 2 | Dòng 48, 79, 94, 111 (`File.AppendAllText`) và dòng 30–31 (`new List<>`) | \*\*DIP\*\* (Dependency Inversion) | Logic nghiệp vụ gọi trực tiếp `File.AppendAllText`, `Console.WriteLine` và tự `new` danh sách lưu trữ bên trong. Không thể đổi nơi ghi log/lưu dữ liệu nếu không sửa code nghiệp vụ, và không thay được bằng bản giả (fake/mock) khi viết unit test. | Tạo các interface (`IAppLogger`, `IClubRepository`, `IMemberRepository`, `IEventRepository`, `INotificationService`), tiêm qua constructor và chỉ `new` class cụ thể tại `Program.cs`. |

| 3 | Dòng 52–63 (`CreateClub`) và dòng 82–83 (`AddMemberToClub`) | \*\*OCP\*\* (Open/Closed) | Dùng chuỗi `if / else if` theo `@gmail.com`, `@yahoo.com` và viết cứng thông báo Email/Slack. Mỗi khi muốn thêm kênh mới (như SMS, Telegram) phải mở hàm cũ ra sửa, dễ gây lỗi dây chuyền. | Áp dụng \*\*Factory Pattern\*\*: tách từng kênh thành class cài `INotificationService` (`EmailNotificationService`, `SmsNotificationService`, `SlackNotificationService`) và tạo qua `NotificationServiceFactory`. |

| 4 | Dòng 88–99 (`CreateEvent`, đặc biệt vòng lặp dòng 96–97) | \*\*SRP \& OCP\*\* | Hàm tạo sự kiện tự duyệt danh sách thành viên để gửi thông báo trực tiếp. Nếu sau này muốn thêm việc ghi log riêng hoặc báo qua SMS khi có sự kiện mới, bắt buộc phải sửa code của `CreateEvent`. | Áp dụng \*\*Observer Pattern\*\*: `EventService` chỉ giữ danh sách `IEventObserver` và gọi `OnEventCreated(...)` cho `LogNotifier` và `EmailNotifier`. |

| 5 | Dòng 103–113 (`PrintClubReport`) | \*\*SRP \& OCP\*\* | Trộn chức năng báo cáo vào lớp quản lý nghiệp vụ và in cứng ra Console (dòng 108). Muốn xuất thêm định dạng CSV hay JSON phải sửa trực tiếp hàm này. | Áp dụng \*\*Strategy Pattern\*\*: tách thành `ReportService.Generate(IReportStrategy)` cùng `ConsoleReportStrategy` và `CsvReportStrategy`. |

| 6 | Dòng 116 (`GetAllClubs`) và thiết kế chung cả class | \*\*ISP \& Encapsulation\*\* | Gom tất cả thao tác đọc và ghi vào cùng một lớp khiến nơi chỉ cần đọc dữ liệu (báo cáo, thống kê) bị phụ thuộc vào các hàm ghi không dùng tới; ngoài ra `GetAllClubs()` trả thẳng `List<Club>` gốc nên bên ngoài có thể tự ý sửa đổi dữ liệu. | Tách interface nhỏ `IClubReader` (chỉ đọc, trả `IReadOnlyList<Club>`) và `IClubRepository : IClubReader`; thêm \*\*Decorator\*\* `LoggingClubRepository` để bọc ghi log tự động. |

