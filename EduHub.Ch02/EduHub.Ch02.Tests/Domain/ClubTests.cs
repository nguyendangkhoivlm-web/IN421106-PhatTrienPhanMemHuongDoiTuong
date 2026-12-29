using System;
using System.Collections.Generic;
using System.Text;
using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain
{
    public class ClubTests
    {
        [Fact]
        public void CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
        {
            // Arrange
            var ev = Event.Create(Guid.NewGuid(), "Workshop SOLID", DateTime.UtcNow.AddDays(5));

            // Act
            Action act = () => ev.CheckIn(Guid.NewGuid());

            // Assert
            Assert.Throws<InvalidOperationException>(act);
        }

        [Fact]
        public void CheckIn_RegisteredMember_RecordsAttendance()
        {
            // Arrange
            var ev = Event.Create(Guid.NewGuid(), "Workshop SOLID", DateTime.UtcNow.AddDays(5));
            var memberId = Guid.NewGuid();
            ev.Register(memberId);

            // Act
            ev.CheckIn(memberId);

            // Assert
            Assert.Contains(memberId, ev.CheckedInMemberIds);
        }

        [Fact]
        public void Register_WhenFullCapacity_ThrowsInvalidOperationException()
        {
            // Arrange
            var ev = Event.Create(Guid.NewGuid(), "Mini Talk", DateTime.UtcNow.AddDays(2), capacity: 1);
            ev.Register(Guid.NewGuid());

            // Act
            Action act = () => ev.Register(Guid.NewGuid());

            // Assert
            Assert.Throws<InvalidOperationException>(act);
        }
    }
}