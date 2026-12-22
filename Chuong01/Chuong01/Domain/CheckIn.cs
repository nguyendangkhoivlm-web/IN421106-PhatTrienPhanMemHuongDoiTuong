using System;
using System.Collections.Generic;
using System.Text;

namespace Chuong01.Domain
{

    /// <summary>
    /// Chứa các hằng số hình thức điểm danh (check-in).
    /// </summary>
    public static class CheckInMethod
    {
        /// <summary>Điểm danh bằng mã QR.</summary>
        public const string QrCode = "QR";

        /// <summary>Điểm danh thủ công.</summary>
        public const string Manual = "Manual";
    }


    internal class CheckIn
    {
        private static readonly string[] ValidMethods = [CheckInMethod.QrCode, CheckInMethod.Manual];

        /// <summary>Mã định danh duy nhất của bản ghi check-in.</summary>
        public Guid Id { get; private set; }

        /// <summary>Mã phiếu đăng ký tương ứng.</summary>
        public Guid RegistrationId { get; private set; }

        /// <summary>Thời điểm điểm danh.</summary>
        public DateTime CheckedInAt { get; private set; }

        /// <summary>Hình thức điểm danh (QR hoặc Manual).</summary>
        public string Method { get; private set; }

        private CheckIn(Guid id, Guid registrationId, DateTime checkedInAt, string method)
        {
            Id = id;
            RegistrationId = registrationId;
            CheckedInAt = checkedInAt;
            Method = method;
        }

        /// <summary>
        /// Tạo mới một bản ghi điểm danh.
        /// </summary>
        public static CheckIn Create(Guid registrationId, string method)
        {
            if (registrationId == Guid.Empty)
                throw new ArgumentException("RegistrationId không hợp lệ.", nameof(registrationId));

            if (!ValidMethods.Contains(method))
                throw new ArgumentException($"Hình thức check-in '{method}' không hợp lệ.", nameof(method));

            return new CheckIn(Guid.NewGuid(), registrationId, DateTime.UtcNow, method);
        }

        /// <summary>
        /// Trả về chuỗi mô tả ngắn gọn thông tin điểm danh.
        /// </summary>
        public string Summary()
            => $"[CheckIn] RegistrationId: {RegistrationId} | Lúc: {CheckedInAt:dd/MM/yyyy HH:mm:ss} | Hình thức: {Method}";
    }
}
