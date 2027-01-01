using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain;

public class EventTests
{
    [Fact]
    public void Create_WithValidData_ReturnsEventWithExpectedProperties()
    {
        // Arrange
        Guid clubId = Guid.NewGuid();
        DateTime date = new(2027, 2, 15, 9, 0, 0);

        // Act
        Event ev = Event.Create(clubId, "Workshop SOLID", date, 50, isOnline: false);

        // Assert
        Assert.NotEqual(Guid.Empty, ev.Id);
        Assert.Equal(clubId, ev.ClubId);
        Assert.Equal("Workshop SOLID", ev.Title);
        Assert.Equal(50, ev.Capacity);
        Assert.False(ev.IsOnline);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    public void Create_WithNonPositiveCapacity_ThrowsArgumentOutOfRangeException(int invalidCapacity)
    {
        // Arrange
        Guid clubId = Guid.NewGuid();

        // Act
        Action act = () => Event.Create(clubId, "Workshop SOLID", DateTime.Now, invalidCapacity);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void HasCapacity_DependsOnRegisteredCount(int registeredCount, bool expected)
    {
        // Arrange
        Event ev = Event.Create(Guid.NewGuid(), "Workshop SOLID", DateTime.Now, 50);

        // Act
        bool result = ev.HasCapacity(registeredCount);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CheckIn_UnregisteredMember_ThrowsInvalidOperationException()
    {
        // Arrange
        Event ev = Event.Create(Guid.NewGuid(), "Workshop SOLID", DateTime.Now, 50);
        Guid unregisteredMemberId = Guid.NewGuid();

        // Act
        Action act = () => ev.CheckIn(unregisteredMemberId);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void CheckIn_RegisteredMember_ReturnsCheckInRecordAndIncrementsCount()
    {
        // Arrange
        Event ev = Event.Create(Guid.NewGuid(), "Workshop SOLID", DateTime.Now, 50);
        Guid memberId = Guid.NewGuid();
        Registration registration = ev.Register(memberId);

        // Act
        CheckIn checkIn = ev.CheckIn(memberId, CheckInMethod.QrCode);

        // Assert
        Assert.Equal(registration.Id, checkIn.RegistrationId);
        Assert.Equal(CheckInMethod.QrCode, checkIn.Method);
        Assert.Equal(1, ev.CheckedInCount);
    }

    [Fact]
    public void Register_WhenEventIsFull_ThrowsInvalidOperationException()
    {
        // Arrange
        Event ev = Event.Create(Guid.NewGuid(), "Mini Seminar", DateTime.Now, capacity: 1);
        ev.Register(Guid.NewGuid());

        // Act
        Action act = () => ev.Register(Guid.NewGuid());

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
