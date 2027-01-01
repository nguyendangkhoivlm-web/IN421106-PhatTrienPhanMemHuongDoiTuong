using EduHub.Domain.Interfaces;

namespace EduHub.Application.Clubs;

// Command chỉ cần mang theo Id của câu lạc bộ muốn xoá
public record DeleteClubCommand(Guid Id);

public class DeleteClubCommandHandler
{
    private readonly IClubRepository _repository;

    public DeleteClubCommandHandler(IClubRepository repository)
    {
        _repository = repository;
    }

    // Vì chỉ chuyển tiếp trực tiếp lời gọi xuống repository (không xử lý thêm gì sau đó)
    // nên có thể return thẳng Task mà không cần thêm từ khoá async/await
    public Task HandleAsync(DeleteClubCommand command, CancellationToken ct = default)
    {
        // TODO 5: Gọi thẳng DeleteAsync; nếu Id không tồn tại, repository sẽ ném KeyNotFoundException
        // để ClubsController bắt được và trả về HTTP 404 Not Found
        return _repository.DeleteAsync(command.Id, ct);
    }
}