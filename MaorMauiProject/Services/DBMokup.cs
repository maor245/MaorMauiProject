using MaorMauiProject.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MaorMauiProject.Services
{
    private List<AppUser> _users = new List<AppUser>();
    public class DBMokup
    {
        _users.Add(new AppUser { UserEmail = "admin@gmail.com", UserPassword = "admin", IsAdmin})
    }
}
