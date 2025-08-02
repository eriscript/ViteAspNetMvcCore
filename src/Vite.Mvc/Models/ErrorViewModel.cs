using System.ComponentModel.DataAnnotations;

namespace Vite.Mvc.Models;

public class ErrorViewModel
{
    public string? RequestId { get; set; }

    public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
}

public class Crud
{
    public Crud()
    {
        Id = Guid.NewGuid();
    }

    public Guid Id { get; set; }

    [Required(ErrorMessage = "O nome � obrigat�rio.")]
    [MinLength(3, ErrorMessage = "O nome deve ter no m�nimo 3 caracteres.")]
    [MaxLength(20, ErrorMessage = "O nome deve ter no m�ximo 20 caracteres.")]
    public string Nome { get; set; } = string.Empty;
}