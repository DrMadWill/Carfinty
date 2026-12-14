using Carfinty.Data;
using Carfinty.Systems;

namespace Carfinty.Controllers;

public class AccountController(AppDbContext db)
{
    public void Login()
    {

        Console.WriteLine(" Account Login ");
        Console.Write(" Please enter email : ");
        var email = Console.ReadLine()?.Trim();
        Console.Write(" Please enter password : ");
        var password = Console.ReadLine();

        if (email == "" || password == "")
        {
            Console.WriteLine(" Please enter valid email address");
        }
        var user = db.Users.FirstOrDefault(u => 
                        u.Email.ToLower() == email.ToLower() 
                                                && u.Password == password);
        if (user == null)
        {
            Console.WriteLine(" Account not found ");
        }
        else
        {
            Session.SetCookie("userId",user.Id.ToString());
            Session.SetCookie("userName",user.FullName);
            Session.SetCookie("phone",user.PhoneNumber);
            var role = db.Roles.FirstOrDefault(r => r.Id == user.RoleId);
            Session.SetCookie("userRole",role.Name);
            Console.WriteLine(" Account Login Success ");
        }
        
    }
    
    
}