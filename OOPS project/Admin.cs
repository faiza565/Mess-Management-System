using System;
using System.Collections.Generic;
using System.Text;

namespace OOPS_project
{
    public class Admin : Person
    {
        public Admin(string email, string password,
                     string fullName, string employeeNumber, string contactNumber)
            : base(email, password, Role.Admin, fullName, employeeNumber, contactNumber)
        {
        }
    }
}
