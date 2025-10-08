using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ModuleThreeApp
{
    public class User
    {
        public int id;
        public string surname;
        public string name;
        public string login;
        public string password;
        public string role;
        public bool isBlocked;
        public DateTime lastEnterDate;

        public User(string surname, 
            string name, 
            string login, 
            string password, 
            string role)
        {
            this.surname = surname;
            this.name = name;
            this.login = login;
            this.password = password;
            this.role = role;
        }
    }
}
