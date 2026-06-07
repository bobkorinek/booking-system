using FestoolBookingSystem.Common.Result;
using FestoolBookingSystem.Domain.Reservations;
using DomainReservationErrors = FestoolBookingSystem.Domain.Reservations.ReservationErrors;

namespace FestoolBookingSystem.Application.Reservations
{
    public class ReservationService(IReservationRepository reservationRepository, IRoomRepository roomRepository)
    {
        public ReservationDto? Get(Guid id) => reservationRepository.Find(new ReservationId(id)) is { } reservation
                ? ReservationDto.CreateFrom(reservation)
                : null;

        public IReadOnlyList<ReservationDto> Search(ReservationSearchSpecification? specification = null) => reservationRepository
                .Search(specification?.ToDomainSearchSpecification())
                .Select(ReservationDto.CreateFrom).ToArray();

        public Result Create(ReservationDto reservation)
        {
            var room = roomRepository.Find(new(reservation.RoomId));

            if (room == null) return Result.Failure(ReservationErrors.RoomNotFound);

            var result = Reservation.Create(new(reservation.Id), room, reservation.Name, reservation.BookedFor, reservation.StartsAt, reservation.EndsAt, reservation.NumberOfAttendees, reservationRepository);

            if (result.IsFailure)
            {
                if (result.Error == DomainReservationErrors.EndNotGreaterThanBeggining)
                {
                    return Result.Failure(ReservationErrors.EndNotGreaterThanBeggining);
                }

                if (result.Error == DomainReservationErrors.ReservationCollidatesWithAnother)
                {
                    return Result.Failure(ReservationErrors.ReservationCollidatesWithAnother);
                }

                if (result.Error == DomainReservationErrors.CapacityOverflow)
                {
                    return Result.Failure(ReservationErrors.CapacityOverflow);
                }

                return Result.Failure(result.Error);
            }

            reservationRepository.Add(result.Value);
            return Result.Success();
        }
    }
}
