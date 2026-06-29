using System.ComponentModel.DataAnnotations;

namespace MiniHelpdesk.Web.ViewModels;

public class CreateTicketViewModel
{
    [Required(ErrorMessage = "Tytuł jest wymagany.")]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    [Required(ErrorMessage = "Autor komentarza jest wymagany.")]
    [StringLength(100)]
    public string CommentAuthor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treść pierwszego komentarza jest wymagana.")]
    public string CommentContent { get; set; } = string.Empty;
}
