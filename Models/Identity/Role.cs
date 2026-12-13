namespace Carfinty.Models.Identity;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; }
    
    public void ShowInfo()
    {
        Console.WriteLine($"Role Information: Id: {Id}, Name: {Name}");
    }
    
    public const string Admin = nameof(Admin);
    public const string Seller = nameof(Seller);
    public const string Buyer = nameof(Buyer);
    
    
    public static List<string> GetAllRoles()
    {
        return new List<string>
        {
            Admin,
            Seller,
            Buyer
        };
    }
    
}