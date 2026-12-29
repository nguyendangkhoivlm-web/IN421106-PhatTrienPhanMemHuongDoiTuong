using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Ch02.Domain
{
    public class Event
    {
        public const int DefaultCapacity = 50;

        private readonly HashSet<Guid> _registeredMemberIds = new();
        private readonly HashSet<Guid> _checkedInMemberIds = new();

        public Guid Id { get; private set; }
        public Guid ClubId { get; private set; }
        public string Title { get; private set; }
        public DateTime Date { get; private set; }
        public int Capacity { get; private set; }

        public IReadOnlyCollection<Guid> RegisteredMemberIds => _registeredMemberIds;
        public IReadOnlyCollection<Guid> CheckedInMemberIds => _checkedInMemberIds;

        private Event(Guid id, Guid clubId, string title, DateTime date, int capacity)
        {
            Id = id;
            ClubId = clubId;
            Title = title;
            Date = date;
            Capacity = capacity;
        }

        public static Event Create(Guid clubId, string title, DateTime date, int capacity = DefaultCapacity)
        {
            if (clubId == Guid.Empty)
                throw new ArgumentException("ClubId không hợp lệ.", nameof(clubId));

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Tiêu đề sự kiện không được để trống.", nameof(title));

            if (capacity <= 0)
                throw new ArgumentOutOfRangeException(nameof(capacity), "Sức chứa phải lớn hơn 0.");

            return new Event(Guid.NewGuid(), clubId, title.Trim(), date, capacity);
        }

        public bool HasCapacity() => _registeredMemberIds.Count < Capacity;

        public void Register(Guid memberId)
        {
            if (memberId == Guid.Empty)
                throw new ArgumentException("MemberId không hợp lệ.", nameof(memberId));

            if (!HasCapacity())
                throw new InvalidOperationException("Sự kiện đã hết chỗ.");

            if (!_registeredMemberIds.Add(memberId))
                throw new InvalidOperationException("Thành viên đã đăng ký sự kiện này trước đó.");
        }

        public void CheckIn(Guid memberId)
        {
            if (!_registeredMemberIds.Contains(memberId))
                throw new InvalidOperationException("Thành viên chưa đăng ký nên không thể check-in.");

            if (!_checkedInMemberIds.Add(memberId))
                throw new InvalidOperationException("Thành viên đã check-in rồi.");
        }
    }
}
