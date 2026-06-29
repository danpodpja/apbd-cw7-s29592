using Microsoft.EntityFrameworkCore.Storage;
using MiniHelpdesk.Web.Models;

namespace MiniHelpdesk.Web.Repositories;

public interface ITicketRepository
{
    Task<List<Ticket>> GetAllAsync();
    Task<Ticket?> GetByIdAsync(int id);
    Task AddAsync(Ticket ticket);
    Task AddCommentAsync(TicketComment comment);
    Task SaveAsync();
    Task<IDbContextTransaction> BeginTransactionAsync();
}
