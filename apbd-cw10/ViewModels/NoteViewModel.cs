using System.ComponentModel.DataAnnotations;

namespace apbd_cw10.ViewModels;

public class NoteViewModel
{
    [Required(ErrorMessage = "Tytuł jest wymagany.")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Treść jest wymagana.")]
    public string Content { get; set; } = string.Empty;
}
