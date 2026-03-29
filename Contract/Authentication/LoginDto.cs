using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Contract
{
    public class LoginDto
    {
        [Required(ErrorMessage = "Username is required!")]
        [EmailAddress(ErrorMessage = "E-Mail is not correct!")]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Password is incorrect!")]
        public string? Password { get; set; }
    }
}
