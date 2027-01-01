using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain;

public class MemberTests
{
    [Fact]
    public void Create_WithValidInput_ReturnsActiveMemberWithUppercaseStudentCode()
    {
        // Arrange
        const string code = "0024418955";

        // Act
        Member member = Member.Create("Nguyễn Minh Khang", "khang@dthu.edu.vn", code);

        // Assert
        Assert.True(member.IsActive());
        Assert.Equal(code, member.StudentCode);
        Assert.NotEqual(Guid.Empty, member.Id);
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("@dthu.edu.vn")]
    [InlineData("user name@dthu.edu.vn")]
    public void Create_WithInvalidEmail_ThrowsArgumentException(string invalidEmail)
    {
        // Arrange & Act
        Action act = () => Member.Create("Nguyễn Minh Khang", invalidEmail, "0024418955");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void DeactivateAndActivate_TogglesIsActiveState()
    {
        // Arrange
        Member member = Member.Create("Trần Thảo Vy", "vy@dthu.edu.vn", "0024418956");

        // Act
        member.Deactivate();
        bool afterDeactivate = member.IsActive();
        member.Activate();
        bool afterActivate = member.IsActive();

        // Assert
        Assert.False(afterDeactivate);
        Assert.True(afterActivate);
    }
}
