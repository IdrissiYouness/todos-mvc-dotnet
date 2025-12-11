using todos_mvc_dotnet.Enums;

namespace todos_mvc_dotnet.Models;

public class Todo
{
    public string Libelle { get; set; }
    
    public string Description { get; set; }
    
    public DateTime DateLimite { get; set; }
    
    public State State { get; set; } = State.Todo;
}