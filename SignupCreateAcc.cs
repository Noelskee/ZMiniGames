using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ZMiniGames
{
    public class SignupCreateAcc
    {
        public string Username { get; set; }
        public string Password { get; set; }

        public SignupCreateAcc(string username, string password)
        {
            Username = username;
            Password = password;
        }
    }
}
