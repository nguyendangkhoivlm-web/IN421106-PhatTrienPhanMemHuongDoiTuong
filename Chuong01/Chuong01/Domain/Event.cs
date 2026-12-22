using System;
using System.Collections.Generic;
using System.Text;

namespace Chuong01.Domain
{
    internal class Event
    {
        /// <summary>Mã định danh duy nhất của sự kiện.</summary>
        public Guid Id { get; private set; }

        /// <summary>Mã CLB tổ chức sự kiện.</summary>
        public Guid ClubId { get; private set; }

        /// <summary>Tiêu đề sự kiện.</summary>
        public string Title { get; private set; }

        /// <summary>Thời gian diễn ra sự kiện.</summary>
        public DateTime Date { get; private set; }

        /// <summary>Số lượng người tham dự tối đa.</summary>
        public int Capacity { get; private set; }

        /// <summary>Sự kiện diễn ra trực tuyến hay trực tiếp.</summary>
        public bool IsOnline { get; private set; }

        private Event(Guid id, Guid clubId, string title, DateTime date, int capacity, bool isOnline)
        {
            Id = id;
            ClubId = clubId;
            Title = title;
            Date = date;
            Capacity = capacity;
            IsOnline = isOnline;
        }

        /// <summary>
        /// Tạo mới một sự kiện với kiểm tra dữ liệu đầu vào.
        /// </summary>
        public static Event Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline)
        {
            if (clubId == Guid.Empty)
                throw new ArgumentException("ClubId không hợp lệ.", nameof(clubId));

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Tiêu đề sự kiện không được để trống.", nameof(title));

            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa phải lớn hơn 0.");

            return new Event(Guid.NewGuid(), clubId, title.Trim(), date, capacity, isOnline);
        }

        /// <summary>
        /// Kiểm tra sự kiện còn chỗ trống so với số lượng đã đăng ký hay không.
        /// </summary>
        public bool HasCapacity(int registeredCount) => registeredCount < Capacity;
    }
}
