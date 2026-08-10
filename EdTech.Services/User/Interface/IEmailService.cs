using Syncortex.EdTech.DTOs.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Syncortex.EdTech.Services.User.Interface
{
    public interface IEmailService
    {
       public bool sentEmail(UserProfile profile);
    }
}
