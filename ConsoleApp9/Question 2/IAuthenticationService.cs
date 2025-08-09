using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9.Question_2
{
    public interface IAuthenticationService
    {
        bool AuthenticateUser (string username, string password);
        bool AuthorizeUser (string username, string role);
    }
}
