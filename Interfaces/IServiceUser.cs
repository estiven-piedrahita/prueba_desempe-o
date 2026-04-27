using pruebaDuvan.Models;
using pruebaDuvan.Response;
namespace pruebaDuvan.Interfaces;

public interface IServiceUser
{
    public ServiceResponse<IEnumerable<User>> GetUsers();
    public ServiceResponse<User> ResgisterUser(User user);

    public ServiceResponse<User> EditUser(User user);
    
}