using System;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using AssetBorrowingSystem.Domain.Exceptions;
using MediatR;

namespace AssetBorrowingSystem.Application.Loans.Commands;

public record ReturnAssetCommand(Guid LoanId) : IRequest;

public class ReturnAssetCommandHandler : IRequestHandler<ReturnAssetCommand>
{
    private readonly IAssetRepository _assetRepository;
    private readonly ILoanRepository _loanRepository;
    private readonly IUnitOfWork _unitOfWork;

    public ReturnAssetCommandHandler(
        IAssetRepository assetRepository, 
        ILoanRepository loanRepository, 
        IUnitOfWork unitOfWork)
    {
        _assetRepository = assetRepository;
        _loanRepository = loanRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Handle(ReturnAssetCommand request, CancellationToken cancellationToken)
    {
        var loan = await _loanRepository.GetByIdAsync(request.LoanId, cancellationToken);
        
        if (loan == null)
            throw new DomainException($"Loan with ID {request.LoanId} not found.");

        loan.ReturnLoan();

        var asset = await _assetRepository.GetByIdAsync(loan.AssetId, cancellationToken);
        if (asset == null)
            throw new DomainException($"Asset associated with loan {loan.Id} not found.");

        asset.Return();

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
