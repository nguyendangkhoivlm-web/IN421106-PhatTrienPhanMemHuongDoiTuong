
using System.Text;
using Chuong01.Domain;

Console.OutputEncoding = Encoding.UTF8;

const string Separator = "--------------------------------------------------";
const int DefaultEventCapacity = 50;

// Bước 1: Tạo CLB "Tech Club"
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 1: TẠO CÂU LẠC BỘ");
var club = Club.Create("Tech Club", "Câu lạc bộ Công nghệ & Lập trình sinh viên");
Console.WriteLine($"Đã tạo CLB: {club.Name} ({club.Description})");

// Bước 2: Thêm 3 thành viên vào CLB
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 2: THÊM 3 THÀNH VIÊN VÀO CLB");
var member1 = Member.Create("Nguyễn Văn An", "an.nv@student.edu.vn", "SV001");
var member2 = Member.Create("Trần Thị Bình", "binh.tt@student.edu.vn", "SV002");
var member3 = Member.Create("Lê Hoàng Cường", "cuong.lh@student.edu.vn", "SV003");

club.AddMember(member1);
club.AddMember(member2);
club.AddMember(member3);
Console.WriteLine($"Tổng số thành viên hiện tại của {club.Name}: {club.MemberCount()}");

// Bước 3: Tạo 1 sự kiện cho CLB
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 3: TẠO SỰ KIỆN");
var workshop = Event.Create(club.Id, "Workshop AI & .NET 10", DateTime.Now.AddDays(7), DefaultEventCapacity, isOnline: false);
Console.WriteLine($"Sự kiện: {workshop.Title} | Sức chứa: {workshop.Capacity} | Còn chỗ: {workshop.HasCapacity(0)}");

// Bước 4: 2 thành viên đăng ký -> Pending -> Confirm()
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 4: ĐĂNG KÝ VÀ XÁC NHẬN THAM DỰ");
var registrations = new List<Registration>();

var reg1 = Registration.Create(member1.Id, workshop.Id);
var reg2 = Registration.Create(member2.Id, workshop.Id);
registrations.AddRange([reg1, reg2]);

Console.WriteLine($"Trạng thái ban đầu - {member1.Name}: {reg1.Status}, {member2.Name}: {reg2.Status}");

reg1.Confirm();
reg2.Confirm();
Console.WriteLine($"Sau khi Confirm()  - {member1.Name}: {reg1.Status}, {member2.Name}: {reg2.Status}");

// Bước 5: 1 thành viên thực hiện check-in
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 5: CHECK-IN TẠI SỰ KIỆN");
var checkIns = new List<CheckIn>();
var checkIn1 = CheckIn.Create(reg1.Id, CheckInMethod.QrCode);
checkIns.Add(checkIn1);
Console.WriteLine(checkIn1.Summary());

// Bước 6: In báo cáo tham dự
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 6: BÁO CÁO THAM DỰ SỰ KIỆN");
Console.WriteLine($"Sự kiện        : {workshop.Title}");
Console.WriteLine($"Số lượt đăng ký: {registrations.Count}");
Console.WriteLine($"Số lượt check-in: {checkIns.Count}");
Console.WriteLine("Danh sách sinh viên đã đăng ký:");

foreach (var reg in registrations)
{
    var member = club.Members.First(m => m.Id == reg.MemberId);
    var isCheckedIn = checkIns.Any(c => c.RegistrationId == reg.Id) ? "Đã check-in" : "Chưa check-in";
    Console.WriteLine($" - {member.Name} ({member.StudentCode}) | Trạng thái: {reg.Status} | {isCheckedIn}");
}

// Bước 7 (Nâng cao): Kiểm thử vi phạm luật nghiệp vụ
Console.WriteLine(Separator);
Console.WriteLine("BƯỚC 7: KIỂM THỬ LUẬT NGHIỆP VỤ (Confirm phiếu đã hủy)");
var reg3 = Registration.Create(member3.Id, workshop.Id);
reg3.Cancel();
try
{
    reg3.Confirm();
}
catch (InvalidOperationException ex)
{
    Console.WriteLine($"Bắt lỗi thành công: {ex.Message}");
}
Console.WriteLine(Separator);