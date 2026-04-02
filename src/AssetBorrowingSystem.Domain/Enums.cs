namespace AssetBorrowingSystem.Domain;

public enum AssetStatus
{
    Free,
    Borrowed,
    Reserved
}

public enum LoanStatus
{
    Active,
    Returned
}

public enum ReservationStatus
{
    Active,
    Cancelled,
    Fulfilled
}
