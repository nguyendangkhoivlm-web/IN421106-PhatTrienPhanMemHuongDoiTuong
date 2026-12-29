using System.Text;
using EduHub.Ch02.Logging;
using EduHub.Ch02.Notifications;
using EduHub.Ch02.Patterns.Observers;
using EduHub.Ch02.Patterns.Strategies;
using EduHub.Ch02.Repositories;
using EduHub.Ch02.Services;

Console.OutputEncoding = Encoding.UTF8;

// 1. Lắp ráp các thành phần (Composition Root)
IAppLogger logger = new ConsoleLogger();
INotificationServiceFactory notificationFactory = new NotificationServiceFactory();
INotificationService emailNotifier = notificationFactory.Create(NotificationChannel.Email);

// Decorator: bọc LoggingClubRepository ra ngoài InMemoryClubRepository
IClubRepository clubRepo = new LoggingClubRepository(new InMemoryClubRepository(), logger);
IMemberRepository memberRepo = new InMemoryMemberRepository();
IEventRepository eventRepo = new InMemoryEventRepository();

IClubService clubService = new ClubService(clubRepo, memberRepo, emailNotifier, logger);
IEventService eventService = new EventService(eventRepo, clubRepo, logger);
IReportService reportService = new ReportService(clubRepo, memberRepo, eventRepo);

// Đăng ký 2 Observer nghe sự kiện mới
eventService.Subscribe(new LogNotifier(logger));
eventService.Subscribe(new EmailNotifier(memberRepo, emailNotifier));

// === Khối 1: Tạo CLB & thêm thành viên ===
Console.WriteLine("== 1. Tạo CLB & thêm thành viên (Decorator ghi [repo]) ==");
var techClub = clubService.CreateClub("Tech Club", "CLB Công nghệ sinh viên", "president@dthu.edu.vn");
var memberA = clubService.AddMember(techClub.Id, "Nguyễn Văn A", "a@student.dthu.edu.vn");
var memberB = clubService.AddMember(techClub.Id, "Trần Thị B", "b@student.dthu.edu.vn");

// === Khối 2: Observer ===
Console.WriteLine("\n== 2. Observer: tạo sự kiện -> 2 observer được báo ==");
var workshop = eventService.CreateEvent(techClub.Id, "Workshop SOLID", DateTime.Now.AddDays(7));
eventService.Register(workshop.Id, memberA.Id);
eventService.Register(workshop.Id, memberB.Id);
eventService.CheckIn(workshop.Id, memberA.Id);

// === Khối 3: Strategy ===
Console.WriteLine("\n== 3. Strategy: báo cáo Console ==");
Console.WriteLine(reportService.Generate(new ConsoleReportStrategy()));

Console.WriteLine("\n== 3b. Strategy: báo cáo CSV ==");
Console.WriteLine(reportService.Generate(new CsvReportStrategy()));

// === Khối 4: Factory ===
Console.WriteLine("\n== 4. Factory: tạo kênh thông báo theo yêu cầu ==");
foreach (var channel in Enum.GetValues<NotificationChannel>())
{
    notificationFactory.Create(channel).Send(memberA.Email, $"Thử kênh {channel}");
}

// === Khối 5: Kiểm tra dữ liệu sai / luật nghiệp vụ ===
Console.WriteLine("\n== 5. Kiểm tra dữ liệu sai ==");
try
{
    eventService.CheckIn(workshop.Id, Guid.NewGuid());
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Bắt lỗi thành công: {ex.Message}");
}