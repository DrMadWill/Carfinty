using Carfinty.Data;
using Carfinty.Extensions;
using Carfinty.Models.Identity;
using Carfinty.Systems;

namespace Carfinty.Controllers;

public class HomeController(AppDbContext db)
{
    
    
    public void Index()
    {
        Console.WriteLine("Welcome to Carfinty!");

        if (Session.GetCookie("userRole") == Role.Admin)
        {
            Console.WriteLine("Hello admin");
        }
        
        // satişda olan productlar.
        
    }


    public void NotFound()
    {
        Console.WriteLine(" >>> Page Not Found ");
        Console.WriteLine(" >>> Please confirm your link ");
    }


}