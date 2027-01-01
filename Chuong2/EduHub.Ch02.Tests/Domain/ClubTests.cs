using EduHub.Ch02.Domain;

namespace EduHub.Ch02.Tests.Domain;

public class ClubTests
{
    [Fact]
    public void Create_WithValidName_ReturnsClubWithNameAndNewId()
    {
        // Arrange
        const string name = "Tech Club";

        // Act
        Club club = Club.Create(name, "Câu lạc bộ công nghệ");

        // Assert
        Assert.Equal(name, club.Name);
        Assert.NotEqual(Guid.Empty, club.Id);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankName_ThrowsArgumentException(string invalidName)
    {
        // Arrange
        const string description = "Mô tả hợp lệ";

        // Act
        Action act = () => Club.Create(invalidName, description);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Fact]
    public void Create_WithNameOver100Chars_ThrowsArgumentException()
    {
        // Arrange
        string tooLongName = new('X', Club.MaxNameLength + 1);

        // Act
        Action act = () => Club.Create(tooLongName, "Mô tả hợp lệ");

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(49, true)]
    [InlineData(50, false)]
    public void HasRoom_DependsOnCurrentMemberCount(int count, bool expected)
    {
        // Arrange
        Club club = Club.Create("Tech Club", "Mô tả");

        // Act
        bool result = club.HasRoom(count);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void AddMember_DuplicateStudentCode_ThrowsInvalidOperationException()
    {
        // Arrange
        Club club = Club.Create("Tech Club", "Mô tả");
        Member first = Member.Create("Nguyễn Văn A", "a@dthu.edu.vn", "0024418955");
        Member duplicate = Member.Create("Nguyễn Văn B", "b@dthu.edu.vn", "0024418955");
        club.AddMember(first);

        // Act
        Action act = () => club.AddMember(duplicate);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }

    [Fact]
    public void AddMember_InactiveMember_ThrowsInvalidOperationException()
    {
        // Arrange
        Club club = Club.Create("Tech Club", "Mô tả");
        Member inactive = Member.Create("Trần Văn C", "c@dthu.edu.vn", "0024410099");
        inactive.Deactivate();

        // Act
        Action act = () => club.AddMember(inactive);

        // Assert
        Assert.Throws<InvalidOperationException>(act);
    }
}
