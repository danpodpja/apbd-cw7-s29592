using Microsoft.EntityFrameworkCore.Storage;
using MiniHelpdesk.Web.Models;
using MiniHelpdesk.Web.Repositories;

namespace MiniHelpdesk.Tests.Fakes;

public class FakeTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = new();
    private readonly List<TicketComment> _comments = new();
    private int _ticketId = 1;
    private int _commentId = 1;

    public bool ShouldFailOnComment { get; set; } = false;

    public Task<List<Ticket>> GetAllAsync() =>
        Task.FromResult(_tickets.ToList());

    public Task<Ticket?> GetByIdAsync(int id)
    {
        var ticket = _tickets.FirstOrDefault(t => t.Id == id);
        if (ticket != null)
            ticket.Comments = _comments.Where(c => c.TicketId == id).ToList();
        return Task.FromResult(ticket);
    }

    public Task AddAsync(Ticket ticket)
    {
        ticket.Id = _ticketId++;
        _tickets.Add(ticket);
        return Task.CompletedTask;
    }

    public Task AddCommentAsync(TicketComment comment)
    {
        if (ShouldFailOnComment)
            throw new InvalidOperationException("Symulowany błąd zapisu komentarza.");
        comment.Id = _commentId++;
        _comments.Add(comment);
        return Task.CompletedTask;
    }

    public Task SaveAsync() => Task.CompletedTask;

    public Task<IDbContextTransaction> BeginTransactionAsync() =>
        Task.FromResult<IDbContextTransaction>(new FakeTransaction());
}

public class FakeTransaction : IDbContextTransaction
{
    public Guid TransactionId => Guid.NewGuid();
    public void Commit() { }
    public Task CommitAsync(CancellationToken ct = default) => Task.CompletedTask;
    public void Rollback() { }
    public Task RollbackAsync(CancellationToken ct = default) => Task.CompletedTask;
    public void Dispose() { }
    public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    public void CreateSavepoint(string name) { }
    public Task CreateSavepointAsync(string name, CancellationToken ct = default) => Task.CompletedTask;
    public void ReleaseSavepoint(string name) { }
    public Task ReleaseSavepointAsync(string name, CancellationToken ct = default) => Task.CompletedTask;
    public void RollbackToSavepoint(string name) { }
    public Task RollbackToSavepointAsync(string name, CancellationToken ct = default) => Task.CompletedTask;
    public bool SupportsSavepoints => false;
}
