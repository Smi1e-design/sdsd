using MediatR;
using Maza.Application.Abstractions.Auth;
using Maza.Application.Abstractions.Persistence;
using Maza.Application.Common.Models;
using Maza.Domain.Entities;
using Maza.Domain.Enums;

namespace Maza.Application.Features.Bookings.Commands.CreateBooking;

public sealed record CreateBookingCommand(BookingRequestDto Request) : IRequest<BookingResponseDto>;

public sealed class CreateBookingCommandHandler(
    ICurrentUserService currentUserService,
    IMazaDbContext dbContext)
    : IRequestHandler<CreateBookingCommand, BookingResponseDto>
{
    public async Task<BookingResponseDto> Handle(CreateBookingCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.IsAuthenticated || currentUserService.UserId is null)
        {
            throw new UnauthorizedAccessException("Authentication is required to create a booking.");
        }

        var booking = new Booking
        {
            VenueId = request.Request.VenueId,
            UserId = currentUserService.UserId.Value,
            BookingAtUtc = request.Request.BookingAtUtc,
            PartySize = request.Request.PartySize,
            ContactName = request.Request.ContactName,
            ContactPhone = request.Request.ContactPhone,
            SpecialRequest = request.Request.SpecialRequest,
            Status = BookingStatus.Pending
        };

        await dbContext.Bookings.AddAsync(booking, cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);

        return new BookingResponseDto(booking.Id, booking.Status.ToString(), booking.BookingAtUtc);
    }
}

