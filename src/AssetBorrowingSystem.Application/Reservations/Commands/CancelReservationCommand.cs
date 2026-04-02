using System;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using AssetBorrowingSystem.Domain.Exceptions;
using MediatR;

namespace AssetBorrowingSystem.Application.Reservations.Commands;

public record CancelReservationCommand(Guid ReservationId) : IRequest;

public class CancelReservationCommandHandler : IRequestHandler<CancelReservationCommand>
{
    private readonly IAssetRepository _assetRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CancelReservationCommandHandler(
        IAssetRepository assetRepository, 
        IReservationRepository reservationRepository, 
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _reservationRepository = reservationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(CancelReservationCommand request, CancellationToken cancellationToken)
    {
        var reservation = await _reservationRepository.GetByIdAsync(request.ReservationId, cancellationToken);
        
        if (reservation == null)
            throw new DomainException($"Reservation with ID {request.ReservationId} not found.");

        reservation.Cancel();

        var asset = await _assetRepository.GetByIdAsync(reservation.AssetId, cancellationToken);
        if (asset == null)
            throw new DomainException($"Asset associated with reservation {reservation.Id} not found.");

        asset.CancelReservation();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
