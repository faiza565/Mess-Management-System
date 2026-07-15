using System;
using System.Collections.Generic;
using System.Text;

namespace OOPS_project
{
    public class ChefSupervisor : Person
    {
        public ChefSupervisor(string email, string password,
                              string fullName, string employeeNumber, string contactNumber)
            : base(email, password, Role.ChefSupervisor, fullName, employeeNumber, contactNumber)
        {
        }
    }
}