using TodoApiProject.Models;

namespace TodoApiProject.Services
{
    public interface IUserService
    {
        IEnumerable<User> GetAll();
        User? GetById(int id);
        User Add(User user);
        User? Update(int id, User user);
        bool Delete(int id);
    }
}
