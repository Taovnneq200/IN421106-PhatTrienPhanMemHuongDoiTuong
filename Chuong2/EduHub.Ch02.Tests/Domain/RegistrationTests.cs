using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain;

public class RegistrationTests
{
    [Fact]
    public void Confirm_PendingRegistration_ChangesStatusToConfirmed()
    {
        // Arrange
        Registration registration = Registration.Create(Guid.NewGuid(), Guid.NewGuid());

        // Act
        registration.Confirm();

        // Assert
        Assert.Equal(RegistrationStatus.Confirmed, registration.Status);
    }

    [Fact]
    public void Confirm_CancelledRegistration_ThrowsInvalidOperationException()
    {
        // Arrange
        Registration registration = Registration.Create(Guid.NewGuid(), Guid.NewGuid());
        registration.Cancel();

        // Act
        Action act = () => registration.Confirm();

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
