using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

// Record bất biến mang dữ liệu đầu vào cho use case tạo CLB
public record CreateClubCommand(string Name, string Description);

public class CreateClubCommandHandler
{
    private const int MaxNameLength = 50;
    private readonly IClubRepository _repository;

    // Nhận interface IClubRepository qua constructor (DI tự truyền bản cụ thể lúc chạy)
    public CreateClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    // Thêm từ khóa async để chờ thao tác lưu dữ liệu bất đồng bộ (await)
    public async Task<Club> HandleAsync(CreateClubCommand command, CancellationToken ct = default)
    {
        // TODO 4a: Kiểm tra tên rỗng hoặc chỉ chứa khoảng trắng -> ném ArgumentException (Controller đổi thành 400)
        if (string.IsNullOrWhiteSpace(command.Name))
            throw new ArgumentException("Tên câu lạc bộ không được để trống.");

        var trimmedName = command.Name.Trim();

        // TODO 4b: Kiểm tra độ dài vượt quá hằng số MaxNameLength (50 ký tự)
        if (trimmedName.Length > MaxNameLength)
            throw new ArgumentException($"Tên câu lạc bộ không được vượt quá {MaxNameLength} ký tự.");

        // TODO 4c: Tạo entity qua factory method Club.Create(...) rồi nhờ kho lưu lại
        var club = Club.Create(trimmedName, command.Description ?? string.Empty);
        await _repository.AddAsync(club, ct);

        // TODO 4d: Trả về đối tượng club vừa tạo (để Controller trả kèm trong HTTP 201)
        return club;
    }
}