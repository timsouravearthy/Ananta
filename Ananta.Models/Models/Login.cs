using System;
using System.ComponentModel.DataAnnotations;

namespace Ananta.Models
{
    public class Login
    {
        [Required(ErrorMessage = "E-mail / Mobile No. is required.")]
        public String Email { get; set; }
        [Required(ErrorMessage = "Password is required.")]
        public String Password { get; set; }
        public bool Remember { get; set; }
        public int RoleID { get; set; }
    }
}