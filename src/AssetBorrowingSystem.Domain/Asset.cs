using System;
using AssetBorrowingSystem.Domain.Exceptions;

namespace AssetBorrowingSystem.Domain;

public class Asset
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public AssetStatus Status { get; private set; }

    // Navigation properties for EF Core
    public ICollection<Loan>? Loans { get; private set; }
    public ICollection<Reservation>? Reservations { get; private set; }

    // Private constructor for EF Core
    private Asset() { }

    public Asset(string name, string description)
    {
        Id = Guid.NewGuid();
        Name = name;
        Description = description;
        Status = AssetStatus.Free;
    }

    public void Borrow()
    {
        if (Status != AssetStatus.Free)
        {
            throw new DomainException($"Cannot borrow asset '{Name}' because it is currently {Status}.");
        }
        
        Status = AssetStatus.Borrowed;
    }

    public void Return()
    {
        if (Status != AssetStatus.Borrowed)
        {
            throw new DomainException($"Cannot return asset '{Name}' because it is not currently borrowed.");
        }

        Status = AssetStatus.Free;
    }

    public void Reserve()
    {
        if (Status != AssetStatus.Free)
        {
            throw new DomainException($"Cannot reserve asset '{Name}' because it is currently {Status}.");
        }

        Status = AssetStatus.Reserved;
    }

    public void CancelReservation()
    {
        if (Status != AssetStatus.Reserved)
        {
            throw new DomainException($"Cannot cancel reservation for asset '{Name}' because its status is {Status}.");
        }

        Status = AssetStatus.Free;
    }
}
