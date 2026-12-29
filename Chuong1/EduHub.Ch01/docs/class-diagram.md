# Sơ đồ lớp sơ bộ (Class Diagram) — EduHub

Sơ đồ lớp mô tả 5 domain entity cốt lõi (`Member`, `Club`, `Event`, `Registration`, `CheckIn`) cùng các lớp hằng số (`RegistrationStatus`, `CheckInMethod`), thể hiện đầy đủ khóa chính (`PK`), khóa ngoại (`FK`), bội số quan hệ (`1`, `0..*`, `0..1`), thuộc tính và phương thức.

```mermaid
classDiagram
    direction TB

    class Member {
        -bool _isActive
        +Guid Id <<PK>>
        +string Name
        +string Email
        +string StudentCode
        +DateTime JoinedAt
        -Member(Guid id, string name, string email, string studentCode, DateTime joinedAt)
        +Create(string name, string email, string studentCode, DateTime? joinedAt) Member$
        +IsActive() bool
        +Activate() void
        +Deactivate() void
        +ToString() string
    }

    class Club {
        -List~Member~ _members
        +Guid Id <<PK>>
        +string Name
        +string Description
        +DateTime CreatedAt
        +IReadOnlyList~Member~ Members
        -Club(Guid id, string name, string description, DateTime createdAt)
        +Create(string name, string description, DateTime? createdAt) Club$
        +AddMember(Member member) void
        +MemberCount() int
        +ToString() string
    }

    class Event {
        +Guid Id <<PK>>
        +Guid ClubId <<FK>>
        +string Title
        +DateTime Date
        +int Capacity
        +bool IsOnline
        -Event(Guid id, Guid clubId, string title, DateTime date, int capacity, bool isOnline)
        +Create(Guid clubId, string title, DateTime date, int capacity, bool isOnline) Event$
        +HasCapacity(int registeredCount) bool
        +ToString() string
    }

    class Registration {
        +Guid Id <<PK>>
        +Guid MemberId <<FK>>
        +Guid EventId <<FK>>
        +DateTime RegisteredAt
        +string Status
        -Registration(Guid id, Guid memberId, Guid eventId, DateTime registeredAt)
        +Create(Guid memberId, Guid eventId, DateTime? registeredAt) Registration$
        +Confirm() void
        +Cancel() void
        +ToString() string
    }

    class CheckIn {
        +Guid Id <<PK>>
        +Guid RegistrationId <<FK>>
        +DateTime CheckedInAt
        +string Method
        -CheckIn(Guid id, Guid registrationId, DateTime checkedInAt, string method)
        +Create(Guid registrationId, string method, DateTime? checkedInAt) CheckIn$
        +Summary() string
        +ToString() string
    }

    class RegistrationStatus {
        <<constants>>
        +string Pending$
        +string Confirmed$
        +string Cancelled$
    }

    class CheckInMethod {
        <<constants>>
        +string QrCode$
        +string Manual$
        +string StudentCard$
        +IReadOnlyCollection~string~ AllowedMethods$
        +IsValid(string method) bool$
    }

    Club "0..*" o-- "0..*" Member : has members
    Club "1" -- "0..*" Event : organizes
    Member "1" -- "0..*" Registration : submits
    Event "1" -- "0..*" Registration : receives
    Registration "1" -- "0..1" CheckIn : records
    Registration ..> RegistrationStatus : uses
    CheckIn ..> CheckInMethod : uses
```

## Bảng tóm tắt quan hệ và khóa

| Class | Khóa chính (PK) | Khóa ngoại (FK) | Bội số & Quan hệ chính |
| :--- | :--- | :--- | :--- |
| `Member` | `Id` | — | Tham gia nhiều `Club` (`0..*`); gửi nhiều `Registration` (`1` → `0..*`) |
| `Club` | `Id` | — | Chứa nhiều `Member` (`0..*` ↔ `0..*`); tổ chức nhiều `Event` (`1` → `0..*`) |
| `Event` | `Id` | `ClubId` → `Club.Id` | Thuộc `1` `Club`; nhận nhiều `Registration` (`1` → `0..*`) |
| `Registration` | `Id` | `MemberId` → `Member.Id`, `EventId` → `Event.Id` | Bảng nối nhiều–nhiều giữa `Member` và `Event`; có tối đa `1` `CheckIn` (`0..1`) |
| `CheckIn` | `Id` | `RegistrationId` → `Registration.Id` | Ghi nhận điểm danh cho đúng `1` `Registration` (`0..1` ở phía `Registration`) |
