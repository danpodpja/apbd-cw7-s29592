using MiniHelpdesk.Web.Models;
using MiniHelpdesk.Web.ViewModels;

namespace MiniHelpdesk.Web.Services;

public interface ITicketService
{
    Task<List<Ticket>> GetAllTicketsAsync();
    Task<Ticket?> GetTicketWithCommentsAsync(int id);
    Task CreateTicketWithCommentAsync(CreateTicketViewModel model);
    Task CloseTicketAsync(int id);
}
