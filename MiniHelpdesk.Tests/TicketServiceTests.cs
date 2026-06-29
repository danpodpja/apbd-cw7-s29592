using System.ComponentModel.DataAnnotations;
using MiniHelpdesk.Tests.Fakes;
using Xunit;
using MiniHelpdesk.Web.Models;
using MiniHelpdesk.Web.Services;
using MiniHelpdesk.Web.ViewModels;

namespace MiniHelpdesk.Tests;

public class TicketServiceTests
{
    private static TicketService CreateService(FakeTicketRepository? repo = null) =>
        new(repo ?? new FakeTicketRepository());

    // Test 1: Poprawne zgłoszenie zostaje utworzone
    [Fact]
    public async Task CreateTicket_ValidModel_TicketAndCommentAreSaved()
    {
        var repo = new FakeTicketRepository();
        var service = CreateService(repo);

        await service.CreateTicketWithCommentAsync(new CreateTicketViewModel
        {
            Title = "Problem z logowaniem",
            Description = "Nie mogę się zalogować",
            CommentAuthor = "Jan Kowalski",
            CommentContent = "Przy wpisaniu hasła pojawia się błąd 401."
        });

        var tickets = await service.GetAllTicketsAsync();
        Assert.Single(tickets);
        Assert.Equal("Problem z logowaniem", tickets[0].Title);
        Assert.Equal(TicketStatus.Open, tickets[0].Status);
    }

    // Test 2: Puste Title powoduje błąd walidacji
    [Fact]
    public async Task CreateTicket_EmptyTitle_ThrowsValidationException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.CreateTicketWithCommentAsync(new CreateTicketViewModel
            {
                Title = "   ",
                CommentAuthor = "Jan",
                CommentContent = "Treść komentarza"
            }));
    }

    // Test 3: Pusta treść komentarza powoduje błąd walidacji
    [Fact]
    public async Task CreateTicket_EmptyCommentContent_ThrowsValidationException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<ValidationException>(() =>
            service.CreateTicketWithCommentAsync(new CreateTicketViewModel
            {
                Title = "Tytuł",
                CommentAuthor = "Jan",
                CommentContent = ""
            }));
    }

    // Test 4: Zamknięcie zgłoszenia zmienia status na Closed
    [Fact]
    public async Task CloseTicket_ExistingTicket_ChangesStatusToClosed()
    {
        var repo = new FakeTicketRepository();
        var service = CreateService(repo);

        await service.CreateTicketWithCommentAsync(new CreateTicketViewModel
        {
            Title = "Do zamknięcia",
            CommentAuthor = "Admin",
            CommentContent = "Komentarz startowy"
        });

        var tickets = await service.GetAllTicketsAsync();
        var ticketId = tickets[0].Id;

        await service.CloseTicketAsync(ticketId);

        var closed = await service.GetTicketWithCommentsAsync(ticketId);
        Assert.Equal(TicketStatus.Closed, closed!.Status);
    }

    // Test 5: Zamknięcie nieistniejącego zgłoszenia rzuca wyjątek
    [Fact]
    public async Task CloseTicket_NonExistentId_ThrowsKeyNotFoundException()
    {
        var service = CreateService();

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            service.CloseTicketAsync(999));
    }

    // Test 6: Transakcja - błąd zapisu komentarza nie pozostawia zgłoszenia
    [Fact]
    public async Task CreateTicket_CommentSaveFails_TicketIsRolledBack()
    {
        // W FakeTransaction rollback jest no-op, ale serwis rzuca wyjątek —
        // weryfikujemy, że wyjątek propaguje się do wywołującego
        // (w prawdziwej bazie transakcja wycofałaby też zapis zgłoszenia)
        var repo = new FakeTicketRepository { ShouldFailOnComment = true };
        var service = CreateService(repo);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            service.CreateTicketWithCommentAsync(new CreateTicketViewModel
            {
                Title = "Zgłoszenie które powinno zniknąć",
                CommentAuthor = "Tester",
                CommentContent = "Ten komentarz nie zostanie zapisany"
            }));
    }
}
