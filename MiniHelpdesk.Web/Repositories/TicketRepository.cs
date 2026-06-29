using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using MiniHelpdesk.Web.Data;
using MiniHelpdesk.Web.Models;

namespace MiniHelpdesk.Web.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Ticket>> GetAllAsync() =>
        await _context.Tickets
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

    public async Task<Ticket?> GetByIdAsync(int id) =>
        await _context.Tickets
            .Include(t => t.Comments.OrderBy(c => c.CreatedAt))
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task AddAsync(Ticket ticket) =>
        await _context.Tickets.AddAsync(ticket);

    public async Task AddCommentAsync(TicketComment comment) =>
        await _context.Comments.AddAsync(comment);

    public async Task SaveAsync() =>
        await _context.SaveChangesAsync();

    public async Task<IDbContextTransaction> BeginTransactionAsync() =>
        await _context.Database.BeginTransactionAsync();
}
