using System;
using System.Collections.Generic;
using System.Text;

namespace Chuong01.Domain
{
    internal class RegistrationStatus
    {
        /// <summary>Đang chờ xác nhận.</summary>
        public const string Pending = "Pending";

        /// <summary>Đã xác nhận tham dự.</summary>
        public const string Confirmed = "Confirmed";

        /// <summary>Đã hủy đăng ký.</summary>
        public const string Cancelled = "Cancelled";
    }

    /// <summary>
    /// Đại diện cho phiếu đăng ký tham dự sự kiện của thành viên.
    /// </summary>
    /// 

    public class Registration
    {
        /// <summary>Mã định danh duy nhất của phiếu đăng ký.</summary>
        public Guid Id { get; private set; }

        /// <summary>Mã thành viên đăng ký.</summary>
        public Guid MemberId { get; private set; }

        /// <summary>Mã sự kiện được đăng ký.</summary>
        public Guid EventId { get; private set; }

        /// <summary>Thời điểm tạo phiếu đăng ký.</summary>
        public DateTime RegisteredAt { get; private set; }

        /// <summary>Trạng thái hiện tại của phiếu đăng ký.</summary>
        public string Status { get; private set; }

        private Registration(Guid id, Guid memberId, Guid eventId, DateTime registeredAt, string status)
        {
            Id = id;
            MemberId = memberId;
            EventId = eventId;
            RegisteredAt = registeredAt;
            Status = status;
        }

        /// <summary>
        /// Tạo mới một phiếu đăng ký với trạng thái mặc định là Pending.
        /// </summary>
        public static Registration Create(Guid memberId, Guid eventId)
        {
            if (memberId == Guid.Empty)
                throw new ArgumentException("MemberId không hợp lệ.", nameof(memberId));

            if (eventId == Guid.Empty)
                throw new ArgumentException("EventId không hợp lệ.", nameof(eventId));

            return new Registration(Guid.NewGuid(), memberId, eventId, DateTime.UtcNow, RegistrationStatus.Pending);
        }

        /// <summary>
        /// Xác nhận phiếu đăng ký. Không thể xác nhận phiếu đã bị hủy.
        /// </summary>
        public void Confirm()
        {
            if (Status == RegistrationStatus.Cancelled)
                throw new InvalidOperationException("Không thể xác nhận phiếu đăng ký đã bị hủy.");

            Status = RegistrationStatus.Confirmed;
        }

        /// <summary>
        /// Hủy phiếu đăng ký.
        /// </summary>
        public void Cancel()
        {
            if (Status == RegistrationStatus.Cancelled)
                throw new InvalidOperationException("Phiếu đăng ký này đã bị hủy trước đó.");

            Status = RegistrationStatus.Cancelled;
        }
    }
}
