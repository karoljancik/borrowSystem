using System;
using AssetBorrowingSystem.Domain.Exceptions;

namespace AssetBorrowingSystem.Domain;

public class Reservation
{
    public Guid Id { get; private set; }
    public Guid AssetId { get; private set; }
    public string ReserverName { get; private set; } = string.Empty;
    public DateTime ReservedFrom { get; private set; }
    public DateTime ReservedTo { get; private set; }
    public ReservationStatus Status { get; private set; }

    public Asset? Asset { get; private set; }

    private Reservation() { }

    public Reservation(Guid assetId, string reserverName, DateTime reservedFrom, DateTime reservedTo)
    {
        Id = Guid.NewGuid();
        AssetId = assetId;
        ReserverName = string.IsNullOrWhiteSpace(reserverName) 
            ? throw new DomainException("Reserver name cannot be empty.") 
            : reserverName;

        if (reservedTo <= reservedFrom)
        {
            throw new DomainException("Reservation end date must be after the start date.");
        }

        if (reservedFrom < DateTime.UtcNow.AddMinutes(-5)) // Allow slight offset
        {
            throw new DomainException("Reservation start date cannot be in the past.");
        }

        ReservedFrom = reservedFrom;
        ReservedTo = reservedTo;
        Status = ReservationStatus.Active;
    }

    public void Cancel()
    {
        if (Status != ReservationStatus.Active)
        {
            throw new DomainException($"Cannot cancel reservation because its status is {Status}.");
        }

        Status = ReservationStatus.Cancelled;
    }

    public void Fulfill()
    {
        if (Status != ReservationStatus.Active)
        {
            throw new DomainException($"Cannot fulfill reservation because its status is {Status}.");
        }

        Status = ReservationStatus.Fulfilled;
    }
}
