using System;
using System.Collections.Generic;
using System.Text;

namespace OOPS_project
{
    public class User : Person
    {
        public User(string email, string password,
                    string fullName, string employeeNumber, string contactNumber)
            : base(email, password, Role.User, fullName, employeeNumber, contactNumber)
        {
        }
    }
}
