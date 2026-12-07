using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Coursey.ViewModels.ViewModels.User
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Enter UserName!")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Enter Password!")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
