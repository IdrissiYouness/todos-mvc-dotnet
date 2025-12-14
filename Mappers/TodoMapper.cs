using todos_mvc_dotnet.Models;
using todos_mvc_dotnet.ViewModels;

namespace todos_mvc_dotnet.Mappers;

public class TodoMapper
{
    public static Todo GetTodoFromTodoAddVm(TodoAddVm vm)
    {
        return new Todo
        {
            Libelle = vm.Libelle,
            Description = vm.Description,
            DateLimite = vm.DateLimite,
        };
    }
    
    public static Todo GetTodoFromTodoEditVm(TodoEditVm vm)
    {
        return new Todo
        {
            Libelle = vm.Libelle,
            Description = vm.Description,
            DateLimite = vm.DateLimite,
            State = vm.State
        };
    }
    
    // todo: turn those typical mappers into generic mappers with reflection
    
}