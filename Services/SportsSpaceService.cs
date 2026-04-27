using pruebaDuvan.DATA;
using pruebaDuvan.Interfaces;
using pruebaDuvan.Models;
using pruebaDuvan.Response;

namespace pruebaDuvan.Services;

public class SportsSpaceService
{
    private readonly AppDbContext _db;

    public SportsSpaceService(AppDbContext context)
    {
        _db = context;
    }
    
    public ServiceResponse<IEnumerable<SportsSpace>> GetSportsSpace()
    {
        var result = new ServiceResponse<IEnumerable<SportsSpace>>();
        try
        {
            var allSportSpace = _db.SportsSpaces.ToList();

            if (!allSportSpace.Any())
            {
                result.success = false;
                result.message = "No SportsSpace found";
                return result;
            }

            result.success = true;
            result.data = allSportSpace;
            result.message = "SportsSpace found with Successfully";
        }
        catch (Exception e)
        {
            result.success = false;
            result.message = "Error : " + e.Message;
        }

        return result;
    }
    
    public ServiceResponse<SportsSpace> ResgisterSportsSpace(SportsSpace sportsSpace)
    {
        var result = new ServiceResponse<SportsSpace>();
        // valid that exist
        // try
        // {
        //     var ExistSportsSpace = _db.SportsSpaces.FirstOrDefault(s => s.Email == SportsSpace.Email 
        //                                                                || s.identityDocument == SportsSpace.identityDocument);
        //
        //     if (ExistSportsSpace != null)
        //     {
        //         result.success = false;
        //         result.message = "SportsSpace already exists";
        //         return result;
        //     }
        //     _db.SportsSpace.Add(SportsSpace);
        //     _db.SaveChanges();
        //     result.success = true;
        //     result.message = "SportsSpace successfully registered";
        // }
        // catch (Exception e)
        // {
        //     result.success = false;
        //     result.message = "Error : " + e.Message;
        //
        // }
    
        return result;
    }
    
    

    
    
    
}