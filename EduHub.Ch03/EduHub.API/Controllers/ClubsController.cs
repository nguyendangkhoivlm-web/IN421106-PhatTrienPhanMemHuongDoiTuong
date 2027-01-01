using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace EduHub.API.Controllers;

/// <summary>Quản lý câu lạc bộ. Controller chỉ nhận request, gọi handler của Application rồi trả status code.</summary>
[ApiController]
[Route("api/clubs")]
public class ClubsController : ControllerBase
{
    private readonly GetClubsQueryHandler _getClubsHandler;
    private readonly GetClubByIdQueryHandler _getClubByIdHandler;
    private readonly CreateClubCommandHandler _createClubHandler;
    private readonly DeleteClubCommandHandler _deleteClubHandler;

    public ClubsController(
        GetClubsQueryHandler getClubsHandler,
        GetClubByIdQueryHandler getClubByIdHandler,
        CreateClubCommandHandler createClubHandler,
        DeleteClubCommandHandler deleteClubHandler)
    {
        _getClubsHandler = getClubsHandler;
        _getClubByIdHandler = getClubByIdHandler;
        _createClubHandler = createClubHandler;
        _deleteClubHandler = deleteClubHandler;
    }

    /// <summary>Lấy danh sách câu lạc bộ.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<Club>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        // TODO 8a: Gọi handler đọc toàn bộ CLB
        var clubs = await _getClubsHandler.HandleAsync(new GetClubsQuery(), ct);

        // TODO 8b: Trả HTTP 200 OK kèm danh sách (mảng rỗng nếu chưa có dữ liệu)
        return Ok(clubs);
    }

    /// <summary>Lấy một câu lạc bộ theo Id.</summary>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(Club), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        // TODO 8c: Gọi handler tìm CLB theo Id
        var club = await _getClubByIdHandler.HandleAsync(new GetClubByIdQuery(id), ct);

        // TODO 8d: Không tìm thấy thì trả 404 Not Found; có thì trả 200 OK kèm dữ liệu CLB
        return club is null ? NotFound() : Ok(club);
    }

    /// <summary>Tạo câu lạc bộ mới.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(Club), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreateClubRequest request, CancellationToken ct)
    {
        try
        {
            // TODO 8e: Đóng gói dữ liệu request thành Command và chuyển cho Application xử lý
            var command = new CreateClubCommand(request.Name, request.Description);
            var club = await _createClubHandler.HandleAsync(command, ct);

            // TODO 8f: Trả HTTP 201 Created kèm header Location trỏ tới endpoint GetById của CLB vừa tạo
            return CreatedAtAction(nameof(GetById), new { id = club.Id }, club);
        }
        catch (ArgumentException ex)
        {
            // TODO 8g: Bắt lỗi validate từ CreateClubCommandHandler -> trả HTTP 400 Bad Request
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>Xoá một câu lạc bộ.</summary>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        try
        {
            // TODO 8h: Gọi handler xoá CLB; thành công trả 204 No Content (không có body)
            await _deleteClubHandler.HandleAsync(new DeleteClubCommand(id), ct);
            return NoContent();
        }
        catch (KeyNotFoundException)
        {
            // TODO 8i: Repository ném KeyNotFoundException khi không thấy Id -> trả 404 Not Found
            return NotFound();
        }
    }
}

/// <summary>Dữ liệu client gửi lên khi tạo CLB (DTO/mapping đầy đủ sẽ học ở Chương 4).</summary>
public record CreateClubRequest(string Name, string Description);