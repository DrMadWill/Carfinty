using Carfinty.Controllers;
using Carfinty.Data;
using Carfinty.Extensions;

namespace Carfinty.Systems;

public class Routing(AppDbContext db)
{
    public void Context()
    {
        var root = "home";

        do
        {
            if (root == "end")
            {
                return;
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
            root = Navigation();

        } while (true);


    }

    // HTML: <a href="home">Home</a> <a href="account/login">Login</a> ...
    // Seçilən variantın route-unu qaytarır.
    private string Navigation()
    {
        var names = new List<string> { "Home", "Login", "Enter link", "Exit" };
        var routes = new List<string> { "home", "account/login", "", "end" };

        var index = Select.Show("Go to :", names);

        // "Enter link" — brauzerin ünvan sətri kimi, linki əl ilə yazırıq
        if (index == 2)
        {
            return Input.Text("Link").ToLower();
        }

        return routes[index];
    }

    public HomeController Home { get; private set; } = new HomeController(db);
    public AccountController Account { get; private set; } = new AccountController(db);




}
