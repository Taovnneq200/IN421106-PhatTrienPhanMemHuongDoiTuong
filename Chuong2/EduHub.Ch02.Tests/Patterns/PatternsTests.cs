using EduHub.Ch02.Abstractions;
using EduHub.Ch02.Domain;
using EduHub.Ch02.Infrastructure.Notifications;
using EduHub.Ch02.Infrastructure.Reporting;
using EduHub.Ch02.Infrastructure.Repositories;
using EduHub.Ch02.Services;

namespace EduHub.Ch02.Tests.Patterns;

public class PatternsTests
{
    [Theory]
    [InlineData(NotificationChannel.Email, typeof(EmailNotificationService))]
    [InlineData(NotificationChannel.Sms, typeof(SmsNotificationService))]
    [InlineData(NotificationChannel.Slack, typeof(SlackNotificationService))]
    public void Factory_Create_ReturnsExpectedNotificationService(NotificationChannel channel, Type expectedType)
    {
        // Arrange
        NotificationServiceFactory factory = new();

        // Act
        INotificationService service = factory.Create(channel);

        // Assert
        Assert.IsType(expectedType, service);
    }

    [Fact]
    public void Factory_Create_WithInvalidChannel_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        NotificationServiceFactory factory = new();
        NotificationChannel invalid = (NotificationChannel)999;

        // Act
        Action act = () => factory.Create(invalid);

        // Assert
        Assert.Throws<ArgumentOutOfRangeException>(act);
    }

    [Fact]
    public void LoggingClubRepository_Add_LogsAndDelegatesToInnerRepository()
    {
        // Arrange
        InMemoryClubRepository inner = new();
        FakeLogger logger = new();
        LoggingClubRepository decorator = new(inner, logger);
        Club club = Club.Create("Tech Club", "Mô tả");

        // Act
        decorator.Add(club);

        // Assert
        Assert.Single(inner.GetAll());
        Assert.Contains(logger.Messages, m => m.Contains("[repo] Add club 'Tech Club'"));
    }

    [Fact]
    public void CsvReportStrategy_Render_FormatsHeaderAndClubRows()
    {
        // Arrange
        CsvReportStrategy strategy = new();
        List<ClubStat> stats = [new ClubStat("Tech Club", 2, 1, 2, 1)];

        // Act
        string csv = strategy.Render(stats);

        // Assert
        Assert.Equal("Club,Members,Events,Registered,CheckedIn\n\"Tech Club\",2,1,2,1", csv);
    }

    [Fact]
    public void EventService_CreateEvent_NotifiesOnlySubscribedObservers()
    {
        // Arrange
        InMemoryClubRepository clubRepo = new();
        Club club = Club.Create("Tech Club", "Mô tả");
        clubRepo.Add(club);

        InMemoryEventRepository eventRepo = new();
        FakeLogger logger = new();
        EventService service = new(clubRepo, eventRepo, logger);

        FakeObserver activeObserver = new();
        FakeObserver removedObserver = new();
        service.Subscribe(activeObserver);
        service.Subscribe(removedObserver);
        service.Unsubscribe(removedObserver);

        // Act
        Event ev = service.CreateEvent(club.Id, "Workshop SOLID", DateTime.Now.AddDays(1));

        // Assert
        Assert.Equal(1, activeObserver.CallCount);
        Assert.Equal(ev.Id, activeObserver.LastEvent?.Id);
        Assert.Equal(0, removedObserver.CallCount);
    }

    private sealed class FakeLogger : IAppLogger
    {
        public List<string> Messages { get; } = [];
        public void Info(string message) => Messages.Add(message);
        public void Warn(string message) => Messages.Add(message);
        public void Error(string message) => Messages.Add(message);
    }

    private sealed class FakeObserver : IEventObserver
    {
        public int CallCount { get; private set; }
        public Event? LastEvent { get; private set; }

        public void OnEventCreated(Event ev, Club club)
        {
            CallCount++;
            LastEvent = ev;
        }
    }
}
