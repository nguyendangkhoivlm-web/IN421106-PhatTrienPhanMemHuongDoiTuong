using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

// Query rỗng (chỉ đọc dữ liệu, không cần tham số đầu vào)
public record GetClubsQuery;

public class GetClubsQueryHandler
{
    private readonly IClubRepository _repository;

    // Nhận interface IClubRepository qua constructor (DI tự bơm bản cài đặt lúc chạy)
    public GetClubsQueryHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    public Task<IEnumerable<Club>> HandleAsync(GetClubsQuery query, CancellationToken ct = default)
    {
        // TODO 2: Gọi thẳng kho dữ liệu để lấy danh sách CLB và trả về Task
        // Không cần thêm async/await vì không xử lý thêm gì sau khi gọi repository
        return _repository.GetAllAsync(ct);
    }
}