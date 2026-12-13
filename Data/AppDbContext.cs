using Carfinty.Models.Identity;

namespace Carfinty.Data;

public class AppDbContext
{
    public AppDbContext()
    {
        
        
        
    }
    
    
    
    public List<Role> Roles { get; set; } = new List<Role>();
    
    public List<User> Users { get; set; } = new List<User>();
    

  

    public void Seed()
    {
        #region Roles

        var roleId = 1;
        foreach (var role in Role.GetAllRoles())
        {
            Roles.Add(new Role
            {
                Id = roleId,
                Name = role
            });
            roleId++;
        }
        
        #endregion

        #region Users

        var users = new List<User>
        {
            new User
            {
                Id = 1,
                FullName = "Admin User",
                Email = "admin@carfinty.com",
                PhoneNumber = "1234567890",
                Password = "admin123",
                RoleId = GetRoleById(Role.Admin)
            },
            new User()
            {
                Id = 2,
                FullName = "Seller User",
                Email = "seller@carfinty.com",
                PhoneNumber = "0987654321",
                Password = "seller123",
                RoleId = GetRoleById(Role.Seller)
            },
            new User()
            {
                Id = 3,
                FullName = "Buyer User",
                Email = "buyer@carfinty.com",
                PhoneNumber = "1111111111",
                Password = "buyer123",
                RoleId = GetRoleById(Role.Buyer)
            },
            new User()
            {
                Id = 4,
                FullName = "Buyer User2",
                Email = "buyer2@carfinty.com",
                PhoneNumber = "2222222222",
                Password = "buyer123",
                RoleId = GetRoleById(Role.Buyer)
            }
        };
        
        Users.AddRange(users);
        
        int GetRoleById(string roleName)
        {
            var role = Roles.FirstOrDefault(r => r.Name == roleName);
            return role?.Id ?? 0;
        }
        #endregion
    }
    
    
    
    
    
    
}