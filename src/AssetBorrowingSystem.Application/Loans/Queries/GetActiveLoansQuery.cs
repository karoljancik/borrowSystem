using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using MediatR;

namespace AssetBorrowingSystem.Application.Loans.Queries;

// Using simple DTO for queries in CQRS is beneficial instead of returning Domain Entities
public record ActiveLoanDto(Guid LoanId, Guid AssetId, string BorrowerName, DateTime BorrowedAt, DateTime DueDate);

public record GetActiveLoansQuery() : IRequest<IEnumerable<ActiveLoanDto>>;

public class GetActiveLoansQueryHandler : IRequestHandler<GetActiveLoansQuery, IEnumerable<ActiveLoanDto>>
{
    private readonly ILoanRepository _loanRepository;

    public GetActiveLoansQueryHandler(ILoanRepository loanRepository)
    {
        _loanRepository = loanRepository;
    }

    public async Task<IEnumerable<ActiveLoanDto>> Handle(GetActiveLoansQuery request, CancellationToken cancellationToken)
    {
        var activeLoans = await _loanRepository.GetActiveLoansAsync(cancellationToken);

        return activeLoans.Select(l => new ActiveLoanDto(
            l.Id,
            l.AssetId,
            l.BorrowerName,
            l.BorrowedAt,
            l.DueDate
        ));
    }
}
