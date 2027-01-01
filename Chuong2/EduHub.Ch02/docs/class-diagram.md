# Sơ đồ lớp kiến trúc sau Refactor — EduHub Ch02

Sơ đồ dưới đây mô tả kiến trúc sau khi refactor `ClubManager` theo 5 nguyên lý **SOLID** và 4 **Design Pattern** trọng tâm (**Factory**, **Decorator**, **Strategy**, **Observer**).

```mermaid
classDiagram
    direction TB

    namespace Domain {
        class Member {
            +Guid Id
            +string Name
            +string Email
            +string StudentCode
            +Create(...) Member$
            +IsActive() bool
        }
        class Club {
            +int MaxMembers$
            +Guid Id
            +string Name
            +IReadOnlyList~Member~ Members
            +Create(...) Club$
            +HasRoom(int count) bool
            +AddMember(Member) void
        }
        class Event {
            +Guid Id
            +Guid ClubId
            +string Title
            +int Capacity
            +Create(...) Event$
            +Register(Guid memberId) Registration
            +CheckIn(Guid memberId, string method) CheckIn
        }
        class Registration {
            +Guid Id
            +Guid MemberId
            +Guid EventId
            +string Status
            +Confirm() void
            +Cancel() void
        }
        class CheckIn {
            +Guid Id
            +Guid RegistrationId
            +string Method
            +Summary() string
        }
    }

    namespace Abstractions_and_Patterns {
        class IAppLogger {
            <<interface>>
            +Info(string message) void
        }
        class IClubReader {
            <<interface>>
            +GetAll() IReadOnlyList~Club~
            +GetById(Guid id) Club?
        }
        class IClubRepository {
            <<interface>>
            +Add(Club club) void
        }
        class INotificationService {
            <<interface>>
            +Send(string to, string message) void
        }
        class INotificationServiceFactory {
            <<interface - Factory>>
            +Create(NotificationChannel channel) INotificationService
        }
        class IReportStrategy {
            <<interface - Strategy>>
            +string Name
            +Render(IReadOnlyList~ClubStat~ stats) string
        }
        class IEventObserver {
            <<interface - Observer>>
            +OnEventCreated(Event ev, Club club) void
        }
        class IEventPlanner {
            <<interface - ISP>>
            +CreateEvent(...) Event
        }
        class IEventRegistration {
            <<interface - ISP>>
            +Register(Guid eventId, Guid memberId) Registration
        }
        class IEventCheckIn {
            <<interface - ISP>>
            +CheckIn(Guid eventId, Guid memberId, string method) CheckIn
        }
    }

    namespace Services_and_Implementations {
        class ClubService
        class EventService
        class KioskCheckIn
        class ReportService
        class LoggingClubRepository {
            <<Decorator>>
            -IClubRepository _inner
            -IAppLogger _logger
        }
        class InMemoryClubRepository
        class ReadOnlyClubRepository
        class NotificationServiceFactory {
            <<Factory>>
        }
        class ConsoleReportStrategy
        class CsvReportStrategy
        class LogNotifier
        class EmailNotifier
    }

    IClubRepository --|> IClubReader
    InMemoryClubRepository ..|> IClubRepository
    LoggingClubRepository ..|> IClubRepository
    LoggingClubRepository o-- IClubRepository : wraps
    LoggingClubRepository --> IAppLogger
    ReadOnlyClubRepository ..|> IClubReader

    NotificationServiceFactory ..|> INotificationServiceFactory
    NotificationServiceFactory ..> INotificationService : creates

    ConsoleReportStrategy ..|> IReportStrategy
    CsvReportStrategy ..|> IReportStrategy
    ReportService --> IReportStrategy
    ReportService --> IClubReader

    LogNotifier ..|> IEventObserver
    EmailNotifier ..|> IEventObserver
    EventService o-- IEventObserver : notifies

    KioskCheckIn ..|> IEventCheckIn
    EventService ..|> IEventPlanner
    EventService ..|> IEventRegistration
    EventService ..|> IEventCheckIn

    ClubService --> IClubRepository
    ClubService --> INotificationService
    ClubService --> IAppLogger

    Club "1" o-- "0..*" Member
    Club "1" -- "0..*" Event
    Event "1" *-- "0..*" Registration
    Event "1" *-- "0..*" CheckIn
```
