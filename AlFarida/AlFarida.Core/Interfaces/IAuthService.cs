using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AlFarida.Core.Models;

namespace AlFarida.Core.Interfaces
{
    public interface IAuthService
    {
        Task<Employee?> LoginAsync(string username, string password);
        string HashPassword(string password);
    }
}
