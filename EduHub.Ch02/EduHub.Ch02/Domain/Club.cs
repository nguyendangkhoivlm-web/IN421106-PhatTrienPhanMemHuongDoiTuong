using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Domain
{
    public class Club
    {
        public const int MaxMembers = 50;
        public const int MaxNameLength = 100;

        public Guid Id { get; private set; }
        public string Name { get; private set; }
        public string Description { get; private set; }
        public DateTime CreatedAt { get; private set; }

        // Constructor private: bắt buộc tạo đối tượng qua Create() để luôn kiểm tra hợp lệ
        private Club(Guid id, string name, string description, DateTime createdAt)
        {
            Id = id;
            Name = name;
            Description = description;
            CreatedAt = createdAt;
        }
    

    public static Club Create(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên CLB không được để trống.", nameof(name));

            var trimmed = name.Trim();
            if (trimmed.Length > MaxNameLength)
                throw new ArgumentException($"Tên CLB không vượt quá {MaxNameLength} ký tự.", nameof(name));

            return new Club(Guid.NewGuid(), trimmed, description?.Trim() ?? string.Empty, DateTime.UtcNow);
        }

        /// <summary>Kiểm tra CLB còn nhận thêm được thành viên không.</summary>
        public bool HasRoom(int currentMemberCount)
        {
            if (currentMemberCount < 0)
                throw new ArgumentOutOfRangeException(nameof(currentMemberCount), "Số thành viên không được âm.");

            return currentMemberCount < MaxMembers;
        }
    }
}
