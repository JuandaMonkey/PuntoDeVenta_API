using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PV_API.DTOs.Auth;

namespace PV_API.Data.Interface
{
    public interface IAuthRepository
    {
        public Task<string> Login(LoginDTO login);
    }
}
