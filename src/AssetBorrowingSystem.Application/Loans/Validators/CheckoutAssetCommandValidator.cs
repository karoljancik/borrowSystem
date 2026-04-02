using AssetBorrowingSystem.Application.Loans.Commands;
using FluentValidation;
using System;

namespace AssetBorrowingSystem.Application.Loans.Validators;

public class CheckoutAssetCommandValidator : AbstractValidator<CheckoutAssetCommand>
{
    public CheckoutAssetCommandValidator()
    {
        RuleFor(x => x.AssetId)
            .NotEmpty().WithMessage("Asset ID must be provided.");

        RuleFor(x => x.BorrowerName)
            .NotEmpty().WithMessage("Borrower name cannot be completely empty.")
            .MinimumLength(3).WithMessage("Borrower name must be at least 3 characters long.");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future.");
    }
}
