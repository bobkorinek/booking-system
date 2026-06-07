using FestoolBookingSystem.Common.Result;
using DomainReservationErrors = FestoolBookingSystem.Domain.Reservations.ReservationErrors;
using ReservationEntity = FestoolBookingSystem.Domain.Reservations.Reservation;
using ReservationIdValue = FestoolBookingSystem.Domain.Reservations.ReservationId;
using ReservationSearchSpec = FestoolBookingSystem.Domain.Reservations.ReservationSearchSpecification;
using RoomEntity = FestoolBookingSystem.Domain.Reservations.Room;
using RoomIdValue = FestoolBookingSystem.Domain.Reservations.RoomId;
using RoomLocationValue = FestoolBookingSystem.Domain.Reservations.RoomLocation;
using ReservationRepository = FestoolBookingSystem.Domain.Reservations.IReservationRepository;

namespace FestoolBookingSystem.Tests.Domain
{
    [TestClass]
    public class ReservationTest
    {
        [TestMethod]
        public void Create_WhenReservationIsValid_ReturnsReservation()
        {
            var room = CreateRoom(capacity: 10);
            var repository = new FakeReservationRepository();
            var startsAt = new DateTime(2026, 6, 7, 9, 0, 0, DateTimeKind.Utc);
            var endsAt = startsAt.AddHours(1);

            var result = ReservationEntity.Create(
                new(Guid.NewGuid()),
                room,
                "Team Sync",
                "Alice",
                startsAt,
                endsAt,
                4,
                repository);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(room.Id, result.Value.RoomId);
            Assert.AreEqual("Team Sync", result.Value.Name);
            Assert.AreEqual("Alice", result.Value.BookedFor);
            Assert.AreEqual(startsAt, result.Value.StartsAt);
            Assert.AreEqual(endsAt, result.Value.EndsAt);
            Assert.AreEqual((ushort)4, result.Value.NumberOfAttendees);
            Assert.AreEqual(1, repository.ExistsForRoomCalls);
        }

        [TestMethod]
        public void Create_WhenEndIsNotGreaterThanBeginning_ReturnsError()
        {
            var room = CreateRoom(capacity: 10);
            var repository = new FakeReservationRepository();
            var startsAt = new DateTime(2026, 6, 7, 10, 0, 0, DateTimeKind.Utc);

            var result = ReservationEntity.Create(
                new(Guid.NewGuid()),
                room,
                "Team Sync",
                "Alice",
                startsAt,
                startsAt,
                4,
                repository);

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(DomainReservationErrors.EndNotGreaterThanBeggining, result.Error);
            Assert.AreEqual(0, repository.ExistsForRoomCalls);
        }

        [TestMethod]
        public void Create_WhenAttendeesExceedCapacity_ReturnsError()
        {
            var room = CreateRoom(capacity: 3);
            var repository = new FakeReservationRepository();

            var result = ReservationEntity.Create(
                new(Guid.NewGuid()),
                room,
                "Team Sync",
                "Alice",
                new DateTime(2026, 6, 7, 9, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 6, 7, 10, 0, 0, DateTimeKind.Utc),
                4,
                repository);

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(DomainReservationErrors.CapacityOverflow, result.Error);
            Assert.AreEqual(0, repository.ExistsForRoomCalls);
        }

        [TestMethod]
        public void Create_WhenReservationAlreadyExists_ReturnsError()
        {
            var room = CreateRoom(capacity: 10);
            var repository = new FakeReservationRepository { ExistsForRoomResult = true };

            var result = ReservationEntity.Create(
                new(Guid.NewGuid()),
                room,
                "Team Sync",
                "Alice",
                new DateTime(2026, 6, 7, 9, 0, 0, DateTimeKind.Utc),
                new DateTime(2026, 6, 7, 10, 0, 0, DateTimeKind.Utc),
                4,
                repository);

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(DomainReservationErrors.ReservationCollidatesWithAnother, result.Error);
            Assert.AreEqual(1, repository.ExistsForRoomCalls);
        }

        private static RoomEntity CreateRoom(ushort capacity) => new((RoomIdValue)Guid.NewGuid(), "Room A", capacity, new RoomLocationValue("HQ", 1), new List<FestoolBookingSystem.Domain.Reservations.Equipment>());

        private sealed class FakeReservationRepository : ReservationRepository
        {
            public bool ExistsForRoomResult { get; set; }
            public int ExistsForRoomCalls { get; private set; }

            public void Add(ReservationEntity booking)
            {
            }

            public ReservationEntity? Find(ReservationIdValue id) => null;

            public IReadOnlyList<ReservationEntity> Search(ReservationSearchSpec? specification = null) => Array.Empty<ReservationEntity>();

            public bool ExistsForRoom(RoomIdValue roomId, DateTime from, DateTime to)
            {
                ExistsForRoomCalls++;
                return ExistsForRoomResult;
            }
        }
    }
}
