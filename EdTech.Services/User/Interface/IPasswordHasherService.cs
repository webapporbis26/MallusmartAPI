using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syncortex.EdTech.Services.User.Interface
{
    public interface IPasswordHasherService
    {
        //public string HashPassword(string password);
        //public bool VerifyPassword(string password, string hashedPassword);
        public  string EncryptPassword(string plainText);
        public  string DecryptPassword(string plainText);
    }
}
