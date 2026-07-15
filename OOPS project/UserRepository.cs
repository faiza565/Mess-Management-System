using System.Collections.Generic;
using System.Linq;

using System.Collections.Generic;
using System.Linq;

namespace OOPS_project
{
    public class UserRepository
    {
        private static UserRepository _instance;
        private List<Person> _users;

        private UserRepository()
        {
            _users = new List<Person>
            {
                new User("ahmed.ali@gmail.com", "user123", "Ahmed Ali", "EMP001", "03001234567"),
                new Admin("admin@gmail.com", "admin123", "Ali Raza", "ADMIN001", "03001112222"),
                new ChefSupervisor("chef@gmail.com", "chef123", "Zainab Bibi", "CHEF001", "03009998888"),
                // Add second employee for testing
                new User("sara.khan@gmail.com", "sara123", "Sara Khan", "EMP002", "03004445555")
            };
        }

        public static UserRepository Instance => _instance ??= new UserRepository();

        public Person FindByEmail(string email)
            => _users.FirstOrDefault(u => u.Email.Equals(email, System.StringComparison.OrdinalIgnoreCase));

        public void UpdateProfileImage(string email, string imagePath)
        {
            var user = FindByEmail(email);
            if (user != null) user.ProfileImagePath = imagePath;
        }
    }
}