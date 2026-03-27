using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace MeuTodo.ViewsModels
{
    public class CreateTodoViewModel
    {
        [Required]
        public string Title {get;set;}
    }
}