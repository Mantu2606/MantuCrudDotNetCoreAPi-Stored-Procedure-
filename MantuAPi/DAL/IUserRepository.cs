using MantuAPi.Model;

namespace MantuAPi.DAL
{
    public interface IUserRepository
    {
        string Insert(User profile);
        string Update(User profile);
        string delete(int id);
        List<User> GetAll();
        User GetById(int id);
    }
}
