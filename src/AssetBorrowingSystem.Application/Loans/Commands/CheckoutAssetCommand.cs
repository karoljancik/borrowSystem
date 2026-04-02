using System;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using AssetBorrowingSystem.Domain;
using AssetBorrowingSystem.Domain.Exceptions;
using MediatR;

namespace AssetBorrowingSystem.Application.Loans.Commands;

public record CheckoutAssetCommand(Guid AssetId, string BorrowerName, DateTime DueDate) : IRequest<Guid>;

public class CheckoutAssetCommandHandler : IRequestHandler<CheckoutAssetCommand, Guid>
{
    private readonly IAssetRepository _assetRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CheckoutAssetCommandHandler(
        IAssetRepository assetRepository, 
        ILoanRepository loanRepository, 
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _loanRepository = loanRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Guid> Handle(CheckoutAssetCommand request, CancellationToken cancellationToken)
    {
        var asset = await _assetRepository.GetByIdAsync(request.AssetId, cancellationToken);
        
        if (asset == null)
            throw new DomainException($"Asset with ID {request.AssetId} not found.");

        // Domain logic: try to borrow
        asset.Borrow(); 

        var loan = new Loan(asset.Id, request.BorrowerName, request.DueDate);

        await _loanRepository.AddAsync(loan, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return loan.Id;
    }
}
