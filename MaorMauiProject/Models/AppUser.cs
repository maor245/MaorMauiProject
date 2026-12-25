using System;
using System.Collections.Generic;
using System.Text;

namespace MaorMauiProject.Models
{
    public class AppUser
    {
        public int id {  get; set; }
        public string? Firstname { get; set; }
        public string? Lastname { get; set; }
        public string? UserEmail { get; set; }
        public string? UserPassword { get; set; }
        public string? UserMobile { get; set; }
        public bool IsAdmin { get; set; } = false;
    }
}
