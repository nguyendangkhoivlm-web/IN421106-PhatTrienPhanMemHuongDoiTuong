using System;
using System.Collections.Generic;
using System.Text;

namespace Chuong01.Domain
{
    internal class Member
    {
        /// <summary>Mã định danh duy nhất của thành viên.</summary>
        public Guid Id { get; private set; }

        /// <summary>Họ và tên thành viên.</summary>
        public string Name { get; private set; }

        /// <summary>Địa chỉ email liên hệ.</summary>
        public string Email { get; private set; }

        /// <summary>Mã số sinh viên.</summary>
        public string StudentCode { get; private set; }

        /// <summary>Thời điểm tham gia hệ thống.</summary>
        public DateTime JoinedAt { get; private set; }

        private Member(Guid id, string name, string email, string studentCode, DateTime joinedAt)
        {
            Id = id;
            Name = name;
            Email = email;
            StudentCode = studentCode;
            JoinedAt = joinedAt;
        }

        /// <summary>
        /// Tạo mới một thực thể Member với kiểm tra dữ liệu đầu vào.
        /// </summary>
        public static Member Create(string name, string email, string studentCode)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên thành viên không được để trống.", nameof(name));

            if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
                throw new ArgumentException("Email không hợp lệ (thiếu ký tự '@').", nameof(email));

            if (string.IsNullOrWhiteSpace(studentCode))
                throw new ArgumentException("Mã sinh viên không được để trống.", nameof(studentCode));

            return new Member(Guid.NewGuid(), name.Trim(), email.Trim(), studentCode.Trim(), DateTime.UtcNow);
        }

        /// <summary>
        /// Kiểm tra thành viên có đang hoạt động hay không.
        /// </summary>
        public bool IsActive() => JoinedAt <= DateTime.UtcNow;
    }
}
