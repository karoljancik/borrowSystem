using System;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using AssetBorrowingSystem.Domain;
using AssetBorrowingSystem.Domain.Exceptions;
using MediatR;

namespace AssetBorrowingSystem.Application.Reservations.Commands;

public record CreateReservationCommand(Guid AssetId, string ReserverName, DateTime ReservedFrom, DateTime ReservedTo) : IRequest<Guid>;

public class CreateReservationCommandHandler : IRequestHandler<CreateReservationCommand, Guid>
{
    private readonly IAssetRepository _assetRepository;
    private readonly IReservationRepository _reservationRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateReservationCommandHandler(
        IAssetRepository assetRepository, 
        IReservationRepository reservationRepository, 
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _reservationRepository = reservationRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CreateReservationCommand request, CancellationToken cancellationToken)
    {
        var asset = await _assetRepository.GetByIdAsync(request.AssetId, cancellationToken);
        
        if (asset == null)
            throw new DomainException($"Asset with ID {request.AssetId} not found.");

        asset.Reserve();

        var reservation = new Reservation(request.AssetId, request.ReserverName, request.ReservedFrom, request.ReservedTo);

        await _reservationRepository.AddAsync(reservation, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return reservation.Id;
    }
}
