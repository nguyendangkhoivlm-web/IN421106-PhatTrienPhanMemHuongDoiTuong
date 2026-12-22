using System;
using System.Collections.Generic;
using System.Text;

namespace Chuong01.Domain
{
    internal class Club
    {
        /// <summary>Mã định danh duy nhất của CLB.</summary>
        public Guid Id { get; private set; }

        /// <summary>Tên câu lạc bộ.</summary>
        public string Name { get; private set; }

        /// <summary>Mô tả hoạt động của CLB.</summary>
        public string Description { get; private set; }

        /// <summary>Thời điểm thành lập CLB.</summary>
        public DateTime CreatedAt { get; private set; }

        /// <summary>Danh sách thành viên thuộc CLB.</summary>
        public List<Member> Members { get; private set; }

        private Club(Guid id, string name, string description, DateTime createdAt)
        {
            Id = id;
            Name = name;
            Description = description;
            CreatedAt = createdAt;
            Members = new List<Member>();
        }

        /// <summary>
        /// Tạo mới một câu lạc bộ.
        /// </summary>
        public static Club Create(string name, string description)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Tên CLB không được để trống.", nameof(name));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Mô tả CLB không được để trống.", nameof(description));

            return new Club(Guid.NewGuid(), name.Trim(), description.Trim(), DateTime.UtcNow);
        }

        /// <summary>
        /// Thêm một thành viên mới vào CLB.
        /// </summary>
        public void AddMember(Member member)
        {
            ArgumentNullException.ThrowIfNull(member);

            if (Members.Any(m => m.Id == member.Id || m.StudentCode == member.StudentCode))
                throw new InvalidOperationException($"Thành viên '{member.Name}' đã có trong CLB.");

            Members.Add(member);
        }

        /// <summary>
        /// Trả về tổng số lượng thành viên hiện tại của CLB.
        /// </summary>
        public int MemberCount() => Members.Count;
    }
}
