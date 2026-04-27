using pruebaDuvan.DATA;
using pruebaDuvan.Interfaces;
using pruebaDuvan.Models;
using pruebaDuvan.Response;

namespace pruebaDuvan.Services;

public class ServiceUser : IServiceUser
{
  private readonly AppDbContext _db;

  public ServiceUser(AppDbContext context)
  {
    _db = context;
  }

  // get all users
  public ServiceResponse<IEnumerable<User>> GetUsers()
  {
    var result = new ServiceResponse<IEnumerable<User>>();

    try
    {
      var AllUsers = _db.Users.ToList();

      if (!AllUsers.Any())
      {
        result.success = false;
        result.message = "No users found";
        return result;
      }

      result.success = true;
      result.data = AllUsers;
      result.message = "Users found with Successfully";
    }
    catch (Exception e)
    {
      result.success = false;
      result.message = "Error : " + e.Message;
    }

    return result;
  }

  // add a user
  public ServiceResponse<User> ResgisterUser(User user)
  {
    var result = new ServiceResponse<User>();
  // valid that exist
    try
    {
      var existUser = _db.Users.FirstOrDefault(u => u.Email == user.Email 
                                                    || u.identityDocument == user.identityDocument);

      if (existUser != null)
      {
        result.success = false;
        result.message = "User already exists";
        return result;
      }
      _db.Users.Add(user);
      _db.SaveChanges();
      result.success = true;
      result.message = "User successfully registered";
    }
    catch (Exception e)
    {
      result.success = false;
      result.message = "Error : " + e.Message;
      
    }
    
    return result;
  }

  public ServiceResponse<User> EditUser(User user)
  {
    var  result = new ServiceResponse<User>();
    try
    {
      var existUser = _db.Users.Find(user.Id);

      if (existUser == null)
      {
        result.success = false;
        result.message = "User not found";
        return result;
      }
      var Document = _db.Users
        .Any( u=> u.identityDocument == user.identityDocument
                  && u.Id !=  user.Id );
 
      if (Document)
      {
        result.success = false;
        result.message = "the document is of other user";
        return result;
      }
 
      //  Check that the email address isn't already in use by another user
     
      var Email = _db.Users
        .Any( u=> u.Email == user.Email
                  && u.Id !=  user.Id );
      if (Email)
      {
        result.success = false;
        result.message = "the Email is of other user";
        return result;
      }
      existUser.Username = user.Username;
      existUser.Email = user.Email;
      existUser.Phone = user.Phone;
      existUser.identityDocument = user.identityDocument;
      
      _db.Users.Update(existUser);
      _db.SaveChanges();
      
    }
    catch (Exception e)
    {
      result.success = false;
      result.message = "Error :  " + e.Message;
    }
    return result;
  }
}
  
