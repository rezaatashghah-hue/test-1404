
using BaseProjet.Interfaces;
using BaseProjet.Models;

namespace BaseProjet.Services
{
    public class UserService : IBaceService<User>
    {
        List<User> users = new List<User>();
        public void Add(User user)
        {
            users.Add(user);
        }
        public List<User> GetAll()
        {
            return users;
        }
    }
      }

    
