using System;
using System.Collections.Generic;
using System.Text;

namespace MaorMauiProject.Models
{
    public class AppUser
    {
        public string? UserEmail { get; set; }
        public string? UserPassword { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
