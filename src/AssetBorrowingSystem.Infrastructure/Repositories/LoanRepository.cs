using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using AssetBorrowingSystem.Domain;
using AssetBorrowingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AssetBorrowingSystem.Infrastructure.Repositories;

public class LoanRepository : ILoanRepository
{
    private readonly ApplicationDbContext _context;

    public LoanRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Loan loan, CancellationToken cancellationToken = default)
    {
        await _context.Loans.AddAsync(loan, cancellationToken);
    }

    public async Task<IEnumerable<Loan>> GetActiveLoansAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Loans
            .Where(l => l.Status == LoanStatus.Active)
            .ToListAsync(cancellationToken);
    }

    public async Task<Loan?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Loans.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);
    }
}
