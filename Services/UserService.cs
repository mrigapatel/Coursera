using UserManagementAPI.Models;

namespace UserManagementAPI.Services
{
    public class UserService
    {
        private readonly List<User> users = new();

        public List<User> GetAll()
        {
            return users;
        }

        public User? GetById(int id)
        {
            return users.FirstOrDefault(u => u.Id == id);
        }

        public void Add(User user)
        {
            user.Id = users.Count + 1;
            users.Add(user);
        }

        public bool Update(int id, User updatedUser)
        {
            var user = GetById(id);
            if (user == null) return false;

            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;

            return true;
        }

        public bool Delete(int id)
        {
            var user = GetById(id);
            if (user == null) return false;

            users.Remove(user);
            return true;
        }
    }
}