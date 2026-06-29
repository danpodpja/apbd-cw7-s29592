using Microsoft.AspNetCore.Mvc;
using MiniHelpdesk.Web.Services;
using MiniHelpdesk.Web.ViewModels;

namespace MiniHelpdesk.Web.Controllers;

public class TicketsController : Controller
{
    private readonly ITicketService _service;

    public TicketsController(ITicketService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index()
    {
        var tickets = await _service.GetAllTicketsAsync();
        return View(tickets);
    }

    public IActionResult Create() => View(new CreateTicketViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTicketViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _service.CreateTicketWithCommentAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var ticket = await _service.GetTicketWithCommentsAsync(id);
        if (ticket == null)
            return NotFound();
        return View(ticket);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id)
    {
        await _service.CloseTicketAsync(id);
        return RedirectToAction(nameof(Details), new { id });
    }
}
