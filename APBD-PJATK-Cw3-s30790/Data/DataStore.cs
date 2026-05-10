using TrainingCenter.Models;

namespace TrainingCenter.Data;

public static class DataStore
{
    public static List<Room> Rooms { get; } = new()
    {
        new Room { Id = 1, Name = "Aula A", BuildingCode = "A", Floor = 0, Capacity = 100, HasProjector = true,  IsActive = true  },
        new Room { Id = 2, Name = "Lab 201", BuildingCode = "B", Floor = 2, Capacity = 24,  HasProjector = true,  IsActive = true  },
        new Room { Id = 3, Name = "Lab 202", BuildingCode = "B", Floor = 2, Capacity = 24,  HasProjector = false, IsActive = true  },
        new Room { Id = 4, Name = "Sala C1",  BuildingCode = "C", Floor = 1, Capacity = 40,  HasProjector = true,  IsActive = true  },
        new Room { Id = 5, Name = "Sala C2",  BuildingCode = "C", Floor = 1, Capacity = 30,  HasProjector = false, IsActive = false },
    };

    public static List<Reservation> Reservations { get; } = new()
    {
        new Reservation { Id = 1, RoomId = 1, OrganizerName = "Jan Nowak",      Topic = "Wykład inauguracyjny", Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(9,  0), EndTime = new TimeOnly(11, 0), Status = "confirmed" },
        new Reservation { Id = 2, RoomId = 2, OrganizerName = "Anna Kowalska",  Topic = "Warsztaty HTTP/REST",  Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(12, 30), Status = "confirmed" },
        new Reservation { Id = 3, RoomId = 2, OrganizerName = "Piotr Wiśniewski",Topic = "Szkolenie SQL",      Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(13, 0), EndTime = new TimeOnly(15, 0), Status = "planned"   },
        new Reservation { Id = 4, RoomId = 4, OrganizerName = "Maria Zielińska", Topic = "Design Thinking",    Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(9,  0), EndTime = new TimeOnly(12, 0), Status = "planned"   },
        new Reservation { Id = 5, RoomId = 1, OrganizerName = "Tomasz Lis",      Topic = "Konferencja .NET",   Date = new DateOnly(2026, 6,  1), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(16, 0), Status = "confirmed" },
        new Reservation { Id = 6, RoomId = 3, OrganizerName = "Ewa Dąbrowska",   Topic = "Kurs Pythona",       Date = new DateOnly(2026, 5, 14), StartTime = new TimeOnly(8,  0), EndTime = new TimeOnly(10, 0), Status = "cancelled" },
    };

    public static int NextRoomId()        => Rooms.Count        == 0 ? 1 : Rooms.Max(r => r.Id) + 1;
    public static int NextReservationId() => Reservations.Count == 0 ? 1 : Reservations.Max(r => r.Id) + 1;
}
