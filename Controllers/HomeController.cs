using Carfinty.Data;

namespace Carfinty.Controllers;

public class HomeController(AppDbContext db)
{
    public void Index()
    {
        Console.WriteLine("Welcome to Carfinty!");
        Console.WriteLine("Seeding data completed.");

        Console.WriteLine("Starting to display seeded data...");

        Console.WriteLine("Roles:");
        foreach (var role in db.Roles)
        {
            role.ShowInfo();
        }

        Console.WriteLine("Users:");
        foreach (var user in db.Users)
        {
            user.ShowInfo();
        }

        
    }
    
    
}