using System.ComponentModel.DataAnnotations;


namespace todos_mvc_dotnet.ViewModels;

public class TodoAddVm
{
    [Required(ErrorMessage = "Le libelle est obligatoire")]
    public string Libelle { get; set; }

    [Required]
    public string Description { get; set; }

    [Required]
    public DateTime DateLimite { get; set; }
    
    //dont ask about state when adding a _todo, it will be set to "_todo" by default
    //doesnt make sense :)
    
}