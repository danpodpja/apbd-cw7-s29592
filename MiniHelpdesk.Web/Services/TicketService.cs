using System.ComponentModel.DataAnnotations;
using MiniHelpdesk.Web.Models;
using MiniHelpdesk.Web.Repositories;
using MiniHelpdesk.Web.ViewModels;

namespace MiniHelpdesk.Web.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;

    public TicketService(ITicketRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Ticket>> GetAllTicketsAsync() =>
        _repository.GetAllAsync();

    public Task<Ticket?> GetTicketWithCommentsAsync(int id) =>
        _repository.GetByIdAsync(id);

    public async Task CreateTicketWithCommentAsync(CreateTicketViewModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Title))
            throw new ValidationException("Tytuł jest wymagany.");
        if (string.IsNullOrWhiteSpace(model.CommentContent))
            throw new ValidationException("Treść pierwszego komentarza jest wymagana.");

        await using var transaction = await _repository.BeginTransactionAsync();
        try
        {
            var ticket = new Ticket
            {
                Title = model.Title.Trim(),
                Description = model.Description?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            await _repository.AddAsync(ticket);
            await _repository.SaveAsync();

            var comment = new TicketComment
            {
                TicketId = ticket.Id,
                Author = model.CommentAuthor.Trim(),
                Content = model.CommentContent.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            await _repository.AddCommentAsync(comment);
            await _repository.SaveAsync();

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task CloseTicketAsync(int id)
    {
        var ticket = await _repository.GetByIdAsync(id);
        if (ticket == null)
            throw new KeyNotFoundException($"Zgłoszenie o id={id} nie istnieje.");

        ticket.Status = TicketStatus.Closed;
        await _repository.SaveAsync();
    }
}
