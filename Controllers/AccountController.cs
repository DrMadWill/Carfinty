using Carfinty.Data;
using Carfinty.Extensions;
using Carfinty.Systems;

namespace Carfinty.Controllers;

public class AccountController(AppDbContext db)
{
    public void Login()
    {

        Container.Center("Account Login");
        var email = Input.Text("Email");
        var password = Input.Password("Password");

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