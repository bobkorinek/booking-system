using FestoolBookingSystem.Application.Reservations;
using FestoolBookingSystem.Domain.Reservations;
using ApplicationReservationErrors = FestoolBookingSystem.Application.Reservations.ReservationErrors;
using ReservationEntity = FestoolBookingSystem.Domain.Reservations.Reservation;
using ReservationIdValue = FestoolBookingSystem.Domain.Reservations.ReservationId;
using ReservationSearchSpec = FestoolBookingSystem.Domain.Reservations.ReservationSearchSpecification;
using RoomEntity = FestoolBookingSystem.Domain.Reservations.Room;
using RoomIdValue = FestoolBookingSystem.Domain.Reservations.RoomId;
using RoomSearchSpec = FestoolBookingSystem.Domain.Reservations.RoomSearchSpecification;
using ReservationRepository = FestoolBookingSystem.Domain.Reservations.IReservationRepository;
using RoomRepository = FestoolBookingSystem.Domain.Reservations.IRoomRepository;

namespace FestoolBookingSystem.Tests.Application.Reservation
{
    [TestClass]
    public class ReservationServiceTest
    {
        [TestMethod]
        public void Create_WhenReservationIsValid_ReturnsSuccessAndStoresReservation()
        {
            var roomId = Guid.NewGuid();
            var reservationId = Guid.NewGuid();
            var room = CreateRoom(roomId, capacity: 10);
            var roomRepository = new FakeRoomRepository(room);
            var reservationRepository = new FakeReservationRepository();
            var service = new ReservationService(reservationRepository, roomRepository);
            var request = CreateReservationDto(reservationId, roomId, attendees: 4);

            var result = service.Create(request);

            Assert.IsTrue(result.IsSuccess);
            Assert.AreEqual(1, reservationRepository.AddedReservations.Count);

            var addedReservation = reservationRepository.AddedReservations.Single();
            Assert.AreEqual(reservationId, addedReservation.Id.Value);
            Assert.AreEqual(roomId, addedReservation.RoomId.Value);
            Assert.AreEqual(request.Name, addedReservation.Name);
            Assert.AreEqual(request.BookedFor, addedReservation.BookedFor);
            Assert.AreEqual(request.StartsAt, addedReservation.StartsAt);
            Assert.AreEqual(request.EndsAt, addedReservation.EndsAt);
            Assert.AreEqual(request.NumberOfAttendees, addedReservation.NumberOfAttendees);
        }

        [TestMethod]
        public void Create_WhenRoomIsMissing_ReturnsRoomNotFound()
        {
            var roomId = Guid.NewGuid();
            var reservationRepository = new FakeReservationRepository();
            var roomRepository = new FakeRoomRepository();
            var service = new ReservationService(reservationRepository, roomRepository);
            var request = CreateReservationDto(Guid.NewGuid(), roomId, attendees: 4);

            var result = service.Create(request);

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(ApplicationReservationErrors.RoomNotFound, result.Error);
            Assert.AreEqual(0, reservationRepository.AddedReservations.Count);
            Assert.AreEqual(0, reservationRepository.ExistsForRoomCalls);
        }

        [TestMethod]
        public void Create_WhenEndIsNotGreaterThanBeginning_ReturnsEndNotGreaterThanBeginning()
        {
            var roomId = Guid.NewGuid();
            var room = CreateRoom(roomId, capacity: 10);
            var roomRepository = new FakeRoomRepository(room);
            var reservationRepository = new FakeReservationRepository();
            var service = new ReservationService(reservationRepository, roomRepository);
            var request = CreateReservationDto(Guid.NewGuid(), roomId, startsAt: new DateTime(2026, 6, 7, 10, 0, 0, DateTimeKind.Utc), endsAt: new DateTime(2026, 6, 7, 10, 0, 0, DateTimeKind.Utc));

            var result = service.Create(request);

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(ApplicationReservationErrors.EndNotGreaterThanBeggining, result.Error);
            Assert.AreEqual(0, reservationRepository.AddedReservations.Count);
            Assert.AreEqual(0, reservationRepository.ExistsForRoomCalls);
        }

        [TestMethod]
        public void Create_WhenReservationCollides_ReturnsCollisionError()
        {
            var roomId = Guid.NewGuid();
            var room = CreateRoom(roomId, capacity: 10);
            var roomRepository = new FakeRoomRepository(room);
            var reservationRepository = new FakeReservationRepository { ExistsForRoomResult = true };
            var service = new ReservationService(reservationRepository, roomRepository);
            var request = CreateReservationDto(Guid.NewGuid(), roomId, attendees: 4);

            var result = service.Create(request);

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(ApplicationReservationErrors.ReservationCollidatesWithAnother, result.Error);
            Assert.AreEqual(0, reservationRepository.AddedReservations.Count);
            Assert.AreEqual(1, reservationRepository.ExistsForRoomCalls);
        }

        [TestMethod]
        public void Create_WhenAttendeesExceedCapacity_ReturnsCapacityOverflow()
        {
            var roomId = Guid.NewGuid();
            var room = CreateRoom(roomId, capacity: 3);
            var roomRepository = new FakeRoomRepository(room);
            var reservationRepository = new FakeReservationRepository();
            var service = new ReservationService(reservationRepository, roomRepository);
            var request = CreateReservationDto(Guid.NewGuid(), roomId, attendees: 4);

            var result = service.Create(request);

            Assert.IsTrue(result.IsFailure);
            Assert.AreEqual(ApplicationReservationErrors.CapacityOverflow, result.Error);
            Assert.AreEqual(0, reservationRepository.AddedReservations.Count);
            Assert.AreEqual(0, reservationRepository.ExistsForRoomCalls);
        }

        private static ReservationDto CreateReservationDto(
            Guid reservationId,
            Guid roomId,
            ushort attendees = 4,
            DateTime? startsAt = null,
            DateTime? endsAt = null)
        {
            var start = startsAt ?? new DateTime(2026, 6, 7, 9, 0, 0, DateTimeKind.Utc);

            return new ReservationDto(
                reservationId,
                roomId,
                "Team Sync",
                "Alice",
                start,
                endsAt ?? start.AddHours(1),
                attendees);
        }

        private static RoomEntity CreateRoom(Guid roomId, ushort capacity) => new((RoomIdValue)roomId, "Room A", capacity, new RoomLocation("HQ", 1), new List<Equipment>());

        private sealed class FakeReservationRepository : ReservationRepository
        {
            public List<ReservationEntity> AddedReservations { get; } = new();
            public bool ExistsForRoomResult { get; set; }
            public int ExistsForRoomCalls { get; private set; }

            public void Add(ReservationEntity booking) => AddedReservations.Add(booking);

            public ReservationEntity? Find(ReservationIdValue id) => AddedReservations.SingleOrDefault(reservation => reservation.Id == id);

            public IReadOnlyList<ReservationEntity> Search(ReservationSearchSpec? specification = null) => AddedReservations;

            public bool ExistsForRoom(RoomIdValue roomId, DateTime from, DateTime to)
            {
                ExistsForRoomCalls++;
                return ExistsForRoomResult;
            }
        }

        private sealed class FakeRoomRepository : RoomRepository
        {
            private readonly Dictionary<Guid, RoomEntity> _rooms = new();

            public FakeRoomRepository(params RoomEntity[] rooms)
            {
                foreach (var room in rooms) _rooms[(Guid)room.Id] = room;
            }

            public void Add(RoomEntity room) => _rooms[(Guid)room.Id] = room;

            public RoomEntity? Find(RoomId id) => _rooms.TryGetValue(id, out var room) ? room : null;

            public IReadOnlyList<RoomEntity> Search(RoomSearchSpec? specification = null) => _rooms.Values.ToArray();
        }
    }
}
