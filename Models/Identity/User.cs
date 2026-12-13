namespace Carfinty.Models.Identity;

public class User
{
    
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; }
    public string Password { get; set; }
    
    public int RoleId { get; set; }

    public override string ToString()
    {
        return $"Id: {Id}, FullName: {FullName}, Email: {Email}, PhoneNumber: {PhoneNumber}, RoleId: {RoleId}";
    }

    public void ShowInfo()
    {
        Console.WriteLine("User Information:" + ToString());
    }

}