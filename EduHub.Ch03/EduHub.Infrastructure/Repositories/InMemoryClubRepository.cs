using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;

namespace EduHub.Infrastructure.Repositories;

// Cài đặt hợp đồng IClubRepository (khai báo ở Domain) theo nguyên lý DIP
public class InMemoryClubRepository : IClubRepository
{
    // static: repository đăng ký Scoped (mỗi HTTP request tạo 1 bản mới)
    // nên _clubs phải là static để dữ liệu vừa POST không bị mất ở lần GET tiếp theo
    private static readonly List<Club> _clubs = new();

    // _lock: khoá đồng bộ, tránh 2 request cùng lúc sửa _clubs gây lỗi dữ liệu
    private static readonly object _lock = new();

    // TODO 1a: Trả về bản sao danh sách _clubs (dùng Task.FromResult vì hàm không có await)
    public Task<IEnumerable<Club>> GetAllAsync(CancellationToken ct = default)
    {
        lock (_lock)
        {
            // .ToList() tạo một danh sách bản sao để bên ngoài không sửa trực tiếp vào _clubs
            return Task.FromResult<IEnumerable<Club>>(_clubs.ToList());
        }
    }

    // TODO 1b: Tìm club theo Id; không thấy thì trả null, KHÔNG ném lỗi
    public Task<Club?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var club = _clubs.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(club);
        }
    }

    // TODO 1c: Thêm club mới vào _clubs
    public Task AddAsync(Club club, CancellationToken ct = default)
    {
        lock (_lock)
        {
            _clubs.Add(club);
        }
        // Hàm trả về Task (không có dữ liệu) nên dùng Task.CompletedTask
        return Task.CompletedTask;
    }

    // TODO 1d: Cập nhật club đã tồn tại theo Id
    public Task UpdateAsync(Club club, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var index = _clubs.FindIndex(c => c.Id == club.Id);
            if (index >= 0)
            {
                _clubs[index] = club;
            }
        }
        return Task.CompletedTask;
    }

    // TODO 1e: Xoá club theo Id; nếu không có phần tử nào bị xoá thì ném KeyNotFoundException
    public Task DeleteAsync(Guid id, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var removedCount = _clubs.RemoveAll(c => c.Id == id);
            if (removedCount == 0)
            {
                throw new KeyNotFoundException($"Không tìm thấy câu lạc bộ có Id: {id}");
            }
        }
        return Task.CompletedTask;
    }
}