using System;
using AssetBorrowingSystem.Domain.Exceptions;

namespace AssetBorrowingSystem.Domain;

public class Loan
{
    public Guid Id { get; private set; }
    public Guid AssetId { get; private set; }
    public string BorrowerName { get; private set; } = string.Empty;
    public DateTime BorrowedAt { get; private set; }
    public DateTime DueDate { get; private set; }
    public DateTime? ReturnedAt { get; private set; }
    public LoanStatus Status { get; private set; }

    public Asset? Asset { get; private set; }

    private Loan() { }

    public Loan(Guid assetId, string borrowerName, DateTime dueDate)
    {
        Id = Guid.NewGuid();
        AssetId = assetId;
        BorrowerName = string.IsNullOrWhiteSpace(borrowerName) 
            ? throw new DomainException("Borrower name cannot be empty.") 
            : borrowerName;
        
        BorrowedAt = DateTime.UtcNow;

        if (dueDate <= BorrowedAt)
        {
            throw new DomainException("Due date must be in the future.");
        }

        DueDate = dueDate;
        Status = LoanStatus.Active;
    }

    public void ReturnLoan()
    {
        if (Status == LoanStatus.Returned)
        {
            throw new DomainException($"Loan '{Id}' is already returned.");
        }

        Status = LoanStatus.Returned;
        ReturnedAt = DateTime.UtcNow;
    }
}
