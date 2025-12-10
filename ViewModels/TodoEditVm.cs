using System.ComponentModel.DataAnnotations;
using todos_mvc_dotnet.Enums;

namespace todos_mvc_dotnet.ViewModels;

public class TodoEditVm  //applying the single resp
{
    [Required(ErrorMessage = "Le libelle est obligatoire")]
    public string Libelle { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    public DateTime DateLimite { get; set; }

    [Required]
    public State State { get; set; }
}