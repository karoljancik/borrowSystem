using System;
using System.Threading;
using System.Threading.Tasks;
using AssetBorrowingSystem.Application.Interfaces;
using AssetBorrowingSystem.Domain;
using AssetBorrowingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AssetBorrowingSystem.Infrastructure.Repositories;

public class ReservationRepository : IReservationRepository
{
    private readonly ApplicationDbContext _context;

    public ReservationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Reservation reservation, CancellationToken cancellationToken = default)
    {
        await _context.Reservations.AddAsync(reservation, cancellationToken);
    }

    public async Task<Reservation?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Reservations.FirstOrDefaultAsync(r => r.Id == id, cancellationToken);
    }
}
