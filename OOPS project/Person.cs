using System;
using System.Collections.Generic;
using System.Text;

namespace OOPS_project
{
    public abstract class Person
    {
        public string Email { get; set; }
        public string Password { get; set; }
        public Role Role { get; protected set; }

        // New properties
        public string FullName { get; set; }
        public string EmployeeNumber { get; set; }
        public string ContactNumber { get; set; }
        public string ProfileImagePath { get; set; } // path to local image file

        protected Person(string email, string password, Role role,
                         string fullName, string empNo, string contactNo)
        {
            Email = email;
            Password = password;
            Role = role;
            FullName = fullName;
            EmployeeNumber = empNo;
            ContactNumber = contactNo;
            ProfileImagePath = null; // default
        }

        public virtual string GetGreeting() => $"Welcome, {FullName ?? Email}";
    }
}