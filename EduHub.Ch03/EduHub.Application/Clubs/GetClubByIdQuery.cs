using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

// Query mang theo Id của câu lạc bộ cần tìm
public record GetClubByIdQuery(Guid Id);

public class GetClubByIdQueryHandler
{
    private readonly IClubRepository _repository;

    public GetClubByIdQueryHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    // Kiểu trả về là Task<Club?> (có dấu ?): cho phép trả về null nếu không tìm thấy
    public Task<Club?> HandleAsync(GetClubByIdQuery query, CancellationToken ct = default)
    {
        // TODO 3: Gọi _repository.GetByIdAsync để tìm CLB theo Id.
        // Nếu không tồn tại, repository trả về null (KHÔNG throw lỗi) để Controller xử lý thành HTTP 404.
        return _repository.GetByIdAsync(query.Id, ct);
    }
}