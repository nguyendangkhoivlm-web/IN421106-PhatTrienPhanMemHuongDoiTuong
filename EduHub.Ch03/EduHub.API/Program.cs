using EduHub.Application.Clubs;
using EduHub.Domain.Interfaces;
using EduHub.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ── Đăng ký services (Dependency Injection) ──────────────────────────────
// TODO 6a & 6b: Khi lớp nào xin interface (hợp đồng), DI container sẽ đưa bản cài đặt tương ứng.
// Dùng AddScoped: mỗi HTTP request tạo 1 bản mới (sau này sang Chương 4 đổi sang EF Core chỉ sửa đúng 2 dòng này)
builder.Services.AddScoped<IClubRepository, InMemoryClubRepository>();
builder.Services.AddScoped<IMemberRepository, InMemoryMemberRepository>();

// TODO 6c: Đăng ký 4 Handler để DI container tự dựng cả chuỗi (Controller -> Handler -> Repository)
builder.Services.AddScoped<GetClubsQueryHandler>();
builder.Services.AddScoped<GetClubByIdQueryHandler>();
builder.Services.AddScoped<CreateClubCommandHandler>();
builder.Services.AddScoped<DeleteClubCommandHandler>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

// TODO 7: Cấu hình tài liệu OpenAPI/Swagger với phiên bản "v1" và tiêu đề "EduHub API"
// Dùng new() để C# tự suy kiểu OpenApiInfo, tránh lỗi khác namespace trên .NET 10
builder.Services.AddSwaggerGen(c =>
    c.SwaggerDoc("v1", new() { Title = "EduHub API", Version = "v1" }));

var app = builder.Build();

// ── Middleware pipeline ───────────────────────────────────────────────────
// Chỉ bật Swagger ở môi trường Development để tránh lộ tài liệu API khi chạy thật (Production)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();    // Sinh file JSON tại /swagger/v1/swagger.json
    app.UseSwaggerUI();  // Trang giao diện thử API tại /swagger
}

// Ánh xạ route từ các class [ApiController]
app.MapControllers();

app.Run();