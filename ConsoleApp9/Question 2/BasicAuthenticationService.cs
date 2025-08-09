using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9.Question_2
{
    public class BasicAuthenticationService : IAuthenticationService
    {
        public string storedUsername = "admin";
        public string storedPassword = "1234";
        public string storedRole = "Admin";

        bool AuthenticateUser (string username, string password)
        {
          return username == storedUsername && password == storedPassword;
        }

        bool IAuthenticationService.AuthenticateUser(string username, string password)
        {
            return AuthenticateUser(username, password);
        }

        bool AuthorizeUser (string username, string role)
        {
            return username == storedUsername && role == storedRole;

        }

        bool IAuthenticationService.AuthorizeUser(string username, string role)
        {
            return AuthorizeUser(username, role);
        }
    }
}
