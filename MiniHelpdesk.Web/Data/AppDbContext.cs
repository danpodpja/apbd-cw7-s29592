using Microsoft.EntityFrameworkCore;
using MiniHelpdesk.Web.Models;

namespace MiniHelpdesk.Web.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<TicketComment> Comments => Set<TicketComment>();
}
