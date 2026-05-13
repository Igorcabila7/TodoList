using System.ComponentModel.DataAnnotations;

namespace MeuTodo.ViewModels
{
    public class CreateTodomodel
    {   
        [Required]
        public string Title {get; set;}
    }
}