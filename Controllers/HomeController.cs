using Carfinty.Data;
using Carfinty.Extensions;
using Carfinty.Models.Identity;
using Carfinty.Models.Products.Cars;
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
        var carsOnSale = db.Cars
            .Where(c => c.Status == CarStatus.InShowroom)
            .ToList();

        // Ana səhifədə yalnız ilk 10 maşını göstəririk
        var firstCars = carsOnSale.Take(10).ToList();

        Console.WriteLine();
        Console.WriteLine(" Cars on sale : " + carsOnSale.Count + " (showing first " + firstCars.Count + ")");

        // Alış qiyməti və maya dəyəri göstərilmir - yalnız satış qiyməti
        Table.Show(firstCars,
            "Id",
            "Brand:CarVariant.Brand.Name",
            "Model:CarVariant.Model",
            "Engine:CarVariant.Engine",
            "Year",
            "Color",
            "Mileage",
            "Price:SalePrice");
    }


    public void NotFound()
    {
        Console.WriteLine(" >>> Page Not Found ");
        Console.WriteLine(" >>> Please confirm your link ");
    }


}