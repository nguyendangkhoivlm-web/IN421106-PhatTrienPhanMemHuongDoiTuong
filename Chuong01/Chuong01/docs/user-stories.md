# EduHub — User Stories

## Actor: Sinh viên

### US-01: Đăng ký tham gia CLB
> "As a Sinh viên, I want to register to join a student club, so that I can participate in club activities and connect with peers."

**Acceptance Criteria:**
- **Given** sinh viên đã có mã sinh viên và email hợp lệ, **When** gửi yêu cầu tham gia CLB, **Then** hệ thống thêm sinh viên vào danh sách thành viên của CLB.
- **Given** sinh viên đã là thành viên của CLB đó, **When** đăng ký lại, **Then** hệ thống từ chối và báo lỗi đã tồn tại.

### US-02: Đăng ký tham dự sự kiện
> "As a Sinh viên, I want to register for a club event, so that I can reserve a seat before the event reaches capacity."

**Acceptance Criteria:**
- **Given** sự kiện vẫn còn chỗ trống (`HasCapacity == true`), **When** sinh viên đăng ký, **Then** hệ thống tạo phiếu đăng ký với trạng thái `Pending`.
- **Given** sự kiện đã đủ số lượng, **When** sinh viên đăng ký, **Then** hệ thống thông báo hết chỗ và không tạo phiếu.

### US-03: Check-in tại sự kiện
> "As a Sinh viên, I want to check in at an event I registered for, so that my attendance is officially recorded."

**Acceptance Criteria:**
- **Given** sinh viên có phiếu đăng ký ở trạng thái `Confirmed`, **When** thực hiện check-in (QR hoặc thủ công), **Then** hệ thống lưu bản ghi `CheckIn` kèm thời gian điểm danh.
- **Given** sinh viên chưa xác nhận hoặc đã hủy đăng ký, **When** thực hiện check-in, **Then** hệ thống từ chối điểm danh.

## Actor: Ban CLB

### US-04: Tạo sự kiện mới
> "As a Ban CLB, I want to create a new event for my club, so that members can view and register for upcoming activities."

**Acceptance Criteria:**
- **Given** thông tin sự kiện hợp lệ (tiêu đề không trống, sức chứa > 0), **When** Ban CLB lưu sự kiện, **Then** sự kiện được gắn với `ClubId` tương ứng.
- **Given** sức chứa nhập vào `<= 0` hoặc tiêu đề trống, **When** tạo sự kiện, **Then** hệ thống báo lỗi validation.

### US-05: Xem báo cáo tham dự sự kiện
> "As a Ban CLB, I want to view the attendance report of an event, so that I can evaluate member engagement."

**Acceptance Criteria:**
- **Given** sự kiện đã có người đăng ký và check-in, **When** Ban CLB xuất báo cáo, **Then** hệ thống hiển thị tổng số đăng ký, tổng số check-in và danh sách tên sinh viên.
- **Given** sự kiện chưa có ai check-in, **When** xuất báo cáo, **Then** số lượng check-in hiển thị là `0`.

## Actor: Admin

### US-06: Quản lý CLB và phê duyệt thành viên
> "As an Admin, I want to manage clubs and approve member registrations, so that club operations remain organized and valid."

**Acceptance Criteria:**
- **Given** có phiếu đăng ký ở trạng thái `Pending`, **When** Admin phê duyệt (`Confirm`), **Then** trạng thái chuyển thành `Confirmed`.
- **Given** phiếu đăng ký đã bị hủy (`Cancelled`), **When** Admin cố gắng phê duyệt lại, **Then** hệ thống ném lỗi nghiệp vụ (`InvalidOperationException`).