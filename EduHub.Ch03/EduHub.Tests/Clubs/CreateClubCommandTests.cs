using EduHub.Application.Clubs;
using EduHub.Domain.Entities;
using EduHub.Domain.Interfaces;
using Moq;

namespace EduHub.Tests.Clubs;

public class CreateClubCommandTests
{
    [Fact]
    public async Task CreateClub_WithValidName_ReturnsCreatedClub()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("Tech Club", "Câu lạc bộ công nghệ");

        // Act
        var result = await handler.HandleAsync(command);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Tech Club", result.Name);
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Once);
    }

    [Fact]
    public async Task CreateClub_WithEmptyName_ThrowsException()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand("", "Description");

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
        mockRepo.Verify(r => r.AddAsync(It.IsAny<Club>(), default), Times.Never);
    }

    [Fact]
    public async Task CreateClub_WithNameLongerThan50Chars_ThrowsException()
    {
        var mockRepo = new Mock<IClubRepository>();
        var handler = new CreateClubCommandHandler(mockRepo.Object);
        var command = new CreateClubCommand(new string('A', 51), "Description");

        await Assert.ThrowsAsync<ArgumentException>(() => handler.HandleAsync(command));
    }
}

public class GetClubsQueryTests
{
    [Fact]
    public async Task GetClubs_WhenEmpty_ReturnsEmptyList()
    {
        // Arrange
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetAllAsync(default))
                .ReturnsAsync(Enumerable.Empty<Club>());
        var handler = new GetClubsQueryHandler(mockRepo.Object);

        // Act
        var result = await handler.HandleAsync(new GetClubsQuery());

        // Assert
        Assert.NotNull(result);
        Assert.Empty(result);
    }
}

// Phần tự viết thêm cho GetClubByIdQueryHandler dùng Moq (Arrange - Act - Assert)
public class GetClubByIdQueryTests
{
    [Fact]
    public async Task GetClubById_WhenIdExists_ReturnsCorrectClub()
    {
        // Arrange: tạo CLB mẫu và dùng Setup dặn kho giả trả về đúng CLB đó khi tìm theo Id
        var club = Club.Create("Tech Club", "Câu lạc bộ công nghệ");
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(club.Id, default))
                .ReturnsAsync(club);

        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act: gọi handler với Id tồn tại
        var result = await handler.HandleAsync(new GetClubByIdQuery(club.Id));

        // Assert: kết quả không null, khớp đúng Id và tên CLB
        Assert.NotNull(result);
        Assert.Equal(club.Id, result!.Id);
        Assert.Equal("Tech Club", result.Name);
    }

    [Fact]
    public async Task GetClubById_WhenIdDoesNotExist_ReturnsNull()
    {
        // Arrange: dặn kho giả trả về null khi tìm một Id không tồn tại
        var missingId = Guid.NewGuid();
        var mockRepo = new Mock<IClubRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(missingId, default))
                .ReturnsAsync((Club?)null);

        var handler = new GetClubByIdQueryHandler(mockRepo.Object);

        // Act: gọi handler với Id không có trong kho
        var result = await handler.HandleAsync(new GetClubByIdQuery(missingId));

        // Assert: trả về null và dùng Verify xác nhận handler có gọi xuống kho đúng 1 lần
        Assert.Null(result);
        mockRepo.Verify(r => r.GetByIdAsync(missingId, default), Times.Once);
    }
}