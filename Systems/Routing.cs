using Carfinty.Controllers;
using Carfinty.Data;
using Carfinty.Extensions;

namespace Carfinty.Systems;

public class Routing(AppDbContext db)
{
    // shearch
    public void Context()
    {

      
        do
        {
            Console.Clear();
            PageLayout.PageDecorator();
            Console.Write("Link : ");
            var root = Console.ReadLine()?.Trim();
            PageLayout.PageDecorator();

            if (root?.ToLowerInvariant() == "end")
            {
                return;
            }

            if (string.IsNullOrEmpty(root))
            {
                root = "home";
            }

            PageLayout.Header();
            switch (root)
            {
                case "home":
                case "home/index":
                    Home.Index();
                    break;
                
                case "account/login":
                    Account.Login();
                    break;
                
                
                default:
                    Home.NotFound();
                    break;
                
            }
            
            
            PageLayout.Footer();
            Console.ReadKey();
            
        } while (true);
        
        
    }

    public HomeController Home { get; private set; } = new HomeController(db);
    public AccountController Account { get; private set; } = new AccountController(db);




}