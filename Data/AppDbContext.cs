using Carfinty.Models.Identity;
using Carfinty.Models.Products.Cars;

namespace Carfinty.Data;

public class AppDbContext
{
    public AppDbContext()
    {
        
        
        
    }
    
    
    
    public List<Role> Roles { get; set; } = new List<Role>();
    
    public List<User> Users { get; set; } = new List<User>();

    public List<Brand> Brands { get; set; } = new List<Brand>();

    public List<CarVariant> CarVariants { get; set; } = new List<CarVariant>();

    public List<Car> Cars { get; set; } = new List<Car>();
  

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

        #region Cars


        #region Brands
        
        Brands.AddRange(new List<Brand>
        {
            new ()
            {
                Id = 1,
                Name = "Audi"
            },
            new ()
            {
                Id = 2,
                Name = "BMW"
            },
            new ()
            {
                Id = 3,
                Name = "Mercedes-Benz"
            },
            new ()
            {
                Id = 4,
                Name = "Toyota"
            },
            new ()
            {
                Id = 5,
                Name = "Hyundai"
            },
            new ()
            {
                Id = 6,
                Name = "Kia"
            },
            new ()
            {
                Id = 7,
                Name = "Volkswagen"
            },
            new ()
            {
                Id = 8,
                Name = "Ford"
            },
            new ()
            {
                Id = 9,
                Name = "Nissan"
            },
            new ()
            {
                Id = 10,
                Name = "Lexus"
            }
        });

        #endregion

        #region CarVariants

        SeedCarVariants();

        #endregion

        #region Cars

        SeedCars();

        #endregion

        #endregion
    }

    // Bir variant yaradıb CarVariants siyahısına əlavə edir.
    // trim: "Standard", "Comfort" və ya "Premium" - imkanlar buna görə seçilir.
    private void AddVariant(int brandId, string model, string generation, string engine,
        FuelType fuelType, double engineVolume, int horsePower,
        Transmission transmission, Drivetrain drivetrain, BodyType bodyType,
        int seatCount, int doorCount, string trim)
    {
        // Hər komplektasiyada olan imkanlar
        var features = new List<CarFeature>
        {
            CarFeature.AirConditioner,
            CarFeature.Abs,
            CarFeature.Esp,
            CarFeature.Airbags,
            CarFeature.Bluetooth
        };

        if (trim == "Comfort" || trim == "Premium")
        {
            features.Add(CarFeature.ClimateControl);
            features.Add(CarFeature.CruiseControl);
            features.Add(CarFeature.ParkingSensors);
            features.Add(CarFeature.RearCamera);
            features.Add(CarFeature.TouchScreen);
            features.Add(CarFeature.AlloyWheels);
            features.Add(CarFeature.RainSensor);
            features.Add(CarFeature.HeatedSeats);
        }

        if (trim == "Premium")
        {
            features.Add(CarFeature.LeatherSeats);
            features.Add(CarFeature.VentilatedSeats);
            features.Add(CarFeature.PanoramicRoof);
            features.Add(CarFeature.KeylessEntry);
            features.Add(CarFeature.StartStopButton);
            features.Add(CarFeature.Camera360);
            features.Add(CarFeature.BlindSpotMonitor);
            features.Add(CarFeature.LaneAssist);
            features.Add(CarFeature.Navigation);
            features.Add(CarFeature.LedHeadlights);
        }

        CarVariants.Add(new CarVariant
        {
            Id = CarVariants.Count + 1,
            BrandId = brandId,
            Brand = Brands.First(b => b.Id == brandId),
            Model = model,
            Generation = generation,
            Trim = trim,
            BodyType = bodyType,
            SeatCount = seatCount,
            DoorCount = doorCount,
            Engine = engine,
            FuelType = fuelType,
            EngineVolume = engineVolume,
            HorsePower = horsePower,
            Transmission = transmission,
            Drivetrain = drivetrain,
            Features = features
        });
    }

    // Hər markadan 20 variant (cəmi 200)
    private void SeedCarVariants()
    {
        // Audi
        AddVariant(1, "A3", "8Y", "35 TFSI", FuelType.Petrol, 1.5, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(1, "A3", "8Y", "30 TDI", FuelType.Diesel, 2.0, 116, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(1, "A4", "B9", "35 TFSI", FuelType.Petrol, 2.0, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(1, "A4", "B9", "40 TDI quattro", FuelType.Diesel, 2.0, 204, Transmission.Robot, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(1, "A4 Avant", "B9", "40 TFSI", FuelType.Petrol, 2.0, 204, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Wagon, 5, 5, "Comfort");
        AddVariant(1, "A5", "F5", "45 TFSI quattro", FuelType.Petrol, 2.0, 265, Transmission.Robot, Drivetrain.AllWheel, BodyType.Coupe, 4, 2, "Premium");
        AddVariant(1, "A6", "C8", "45 TFSI quattro", FuelType.Petrol, 2.0, 245, Transmission.Robot, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(1, "A6", "C8", "40 TDI", FuelType.Diesel, 2.0, 204, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(1, "A6", "C8", "55 TFSI e", FuelType.Hybrid, 2.0, 367, Transmission.Robot, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(1, "A7", "C8", "55 TFSI quattro", FuelType.Petrol, 3.0, 340, Transmission.Robot, Drivetrain.AllWheel, BodyType.Hatchback, 5, 5, "Premium");
        AddVariant(1, "A8", "D5", "55 TFSI quattro", FuelType.Petrol, 3.0, 340, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(1, "A8", "D5", "50 TDI quattro", FuelType.Diesel, 3.0, 286, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(1, "Q3", "F3", "35 TFSI", FuelType.Petrol, 1.5, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(1, "Q5", "FY", "45 TFSI quattro", FuelType.Petrol, 2.0, 265, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(1, "Q5", "FY", "40 TDI quattro", FuelType.Diesel, 2.0, 204, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(1, "Q7", "4M", "55 TFSI quattro", FuelType.Petrol, 3.0, 340, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(1, "Q7", "4M", "50 TDI quattro", FuelType.Diesel, 3.0, 286, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(1, "Q8", "4M", "55 TFSI quattro", FuelType.Petrol, 3.0, 340, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(1, "e-tron", "GE", "55 quattro", FuelType.Electric, 0.0, 408, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(1, "Q4 e-tron", "FZ", "40", FuelType.Electric, 0.0, 204, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Suv, 5, 5, "Comfort");

        // BMW
        AddVariant(2, "1 Series", "F40", "118i", FuelType.Petrol, 1.5, 136, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(2, "2 Series Gran Coupe", "F44", "218i", FuelType.Petrol, 1.5, 136, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(2, "3 Series", "G20", "320i", FuelType.Petrol, 2.0, 184, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(2, "3 Series", "G20", "320d", FuelType.Diesel, 2.0, 190, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(2, "3 Series", "G20", "330e", FuelType.Hybrid, 2.0, 292, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(2, "3 Series", "G20", "M340i xDrive", FuelType.Petrol, 3.0, 374, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(2, "4 Series", "G22", "420i", FuelType.Petrol, 2.0, 184, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Coupe, 4, 2, "Comfort");
        AddVariant(2, "5 Series", "G30", "520i", FuelType.Petrol, 2.0, 184, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(2, "5 Series", "G30", "520d", FuelType.Diesel, 2.0, 190, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(2, "5 Series", "G30", "530e", FuelType.Hybrid, 2.0, 292, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(2, "5 Series", "G30", "540i xDrive", FuelType.Petrol, 3.0, 340, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(2, "7 Series", "G11", "730d", FuelType.Diesel, 3.0, 265, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(2, "7 Series", "G11", "750i xDrive", FuelType.Petrol, 4.4, 530, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(2, "X1", "F48", "sDrive18i", FuelType.Petrol, 1.5, 140, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(2, "X3", "G01", "xDrive20i", FuelType.Petrol, 2.0, 184, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(2, "X3", "G01", "xDrive20d", FuelType.Diesel, 2.0, 190, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(2, "X5", "G05", "xDrive40i", FuelType.Petrol, 3.0, 340, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(2, "X5", "G05", "xDrive30d", FuelType.Diesel, 3.0, 265, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(2, "X6", "G06", "xDrive40i", FuelType.Petrol, 3.0, 340, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(2, "iX3", "G08", "Electric", FuelType.Electric, 0.0, 286, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Suv, 5, 5, "Premium");

        // Mercedes-Benz
        AddVariant(3, "A-Class", "W177", "A 180", FuelType.Petrol, 1.3, 136, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(3, "A-Class Sedan", "V177", "A 200", FuelType.Petrol, 1.3, 163, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(3, "CLA", "C118", "CLA 200", FuelType.Petrol, 1.3, 163, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(3, "C-Class", "W205", "C 180", FuelType.Petrol, 1.6, 156, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(3, "C-Class", "W206", "C 200", FuelType.Petrol, 1.5, 204, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(3, "C-Class", "W206", "C 220 d", FuelType.Diesel, 2.0, 200, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(3, "C-Class", "W206", "C 300 e", FuelType.Hybrid, 2.0, 313, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(3, "E-Class", "W213", "E 200", FuelType.Petrol, 2.0, 197, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(3, "E-Class", "W213", "E 220 d", FuelType.Diesel, 2.0, 194, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(3, "E-Class", "W213", "E 300 e", FuelType.Hybrid, 2.0, 320, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(3, "E-Class", "W213", "E 450 4MATIC", FuelType.Petrol, 3.0, 367, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(3, "S-Class", "W223", "S 350 d", FuelType.Diesel, 3.0, 286, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(3, "S-Class", "W223", "S 500 4MATIC", FuelType.Petrol, 3.0, 435, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(3, "GLA", "H247", "GLA 200", FuelType.Petrol, 1.3, 163, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(3, "GLC", "X253", "GLC 200 4MATIC", FuelType.Petrol, 2.0, 197, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(3, "GLC", "X253", "GLC 220 d 4MATIC", FuelType.Diesel, 2.0, 194, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(3, "GLE", "V167", "GLE 350 d 4MATIC", FuelType.Diesel, 3.0, 272, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(3, "GLE", "V167", "GLE 450 4MATIC", FuelType.Petrol, 3.0, 367, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(3, "GLS", "X167", "GLS 450 4MATIC", FuelType.Petrol, 3.0, 367, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(3, "EQC", "N293", "EQC 400 4MATIC", FuelType.Electric, 0.0, 408, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");

        // Toyota
        AddVariant(4, "Yaris", "XP210", "1.5 Hybrid", FuelType.Hybrid, 1.5, 116, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(4, "Corolla", "E210", "1.6", FuelType.Petrol, 1.6, 122, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(4, "Corolla", "E210", "1.8 Hybrid", FuelType.Hybrid, 1.8, 122, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(4, "Corolla Hatchback", "E210", "2.0 Hybrid", FuelType.Hybrid, 2.0, 180, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(4, "Camry", "XV70", "2.0", FuelType.Petrol, 2.0, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(4, "Camry", "XV70", "2.5", FuelType.Petrol, 2.5, 200, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(4, "Camry", "XV70", "2.5 Hybrid", FuelType.Hybrid, 2.5, 218, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(4, "Camry", "XV70", "3.5 V6", FuelType.Petrol, 3.5, 301, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(4, "C-HR", "AX10", "1.8 Hybrid", FuelType.Hybrid, 1.8, 122, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(4, "C-HR", "AX10", "1.2 Turbo", FuelType.Petrol, 1.2, 116, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(4, "RAV4", "XA50", "2.0", FuelType.Petrol, 2.0, 173, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(4, "RAV4", "XA50", "2.5", FuelType.Petrol, 2.5, 203, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(4, "RAV4", "XA50", "2.5 Hybrid", FuelType.Hybrid, 2.5, 222, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(4, "Highlander", "XU70", "3.5 V6", FuelType.Petrol, 3.5, 295, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(4, "Highlander", "XU70", "2.5 Hybrid", FuelType.Hybrid, 2.5, 248, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(4, "Land Cruiser Prado", "J150", "2.7", FuelType.Petrol, 2.7, 163, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Comfort");
        AddVariant(4, "Land Cruiser Prado", "J150", "2.8 D-4D", FuelType.Diesel, 2.8, 204, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(4, "Land Cruiser", "J300", "3.5 V6 Twin Turbo", FuelType.Petrol, 3.5, 415, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(4, "Land Cruiser", "J300", "3.3 D", FuelType.Diesel, 3.3, 309, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(4, "Hilux", "AN120", "2.4 D-4D", FuelType.Diesel, 2.4, 150, Transmission.Manual, Drivetrain.AllWheel, BodyType.Pickup, 5, 4, "Standard");

        // Hyundai
        AddVariant(5, "i20", "BC3", "1.2", FuelType.Petrol, 1.2, 84, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(5, "i30", "PD", "1.5", FuelType.Petrol, 1.5, 110, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(5, "Accent", "HC", "1.4", FuelType.Petrol, 1.4, 100, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(5, "Accent", "HC", "1.6", FuelType.Petrol, 1.6, 123, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(5, "Elantra", "CN7", "1.6", FuelType.Petrol, 1.6, 123, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(5, "Elantra", "CN7", "2.0", FuelType.Petrol, 2.0, 149, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(5, "Elantra", "CN7", "1.6 Hybrid", FuelType.Hybrid, 1.6, 141, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(5, "Sonata", "DN8", "2.0", FuelType.Petrol, 2.0, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(5, "Sonata", "DN8", "2.5", FuelType.Petrol, 2.5, 180, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(5, "Sonata", "DN8", "2.0 Hybrid", FuelType.Hybrid, 2.0, 192, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(5, "Kona", "OS", "2.0", FuelType.Petrol, 2.0, 149, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(5, "Kona", "OS", "Electric", FuelType.Electric, 0.0, 204, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(5, "Creta", "SU2", "1.6", FuelType.Petrol, 1.6, 123, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(5, "Tucson", "NX4", "2.0", FuelType.Petrol, 2.0, 156, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(5, "Tucson", "NX4", "1.6 T-GDI", FuelType.Petrol, 1.6, 180, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(5, "Tucson", "NX4", "2.0 CRDi", FuelType.Diesel, 2.0, 186, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(5, "Santa Fe", "TM", "2.5", FuelType.Petrol, 2.5, 180, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Comfort");
        AddVariant(5, "Santa Fe", "TM", "2.2 CRDi", FuelType.Diesel, 2.2, 200, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(5, "Palisade", "LX2", "3.8 V6", FuelType.Petrol, 3.8, 295, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(5, "Ioniq 5", "NE", "Electric", FuelType.Electric, 0.0, 217, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Suv, 5, 5, "Premium");

        // Kia
        AddVariant(6, "Picanto", "JA", "1.2", FuelType.Petrol, 1.2, 84, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(6, "Rio", "YB", "1.4", FuelType.Petrol, 1.4, 100, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(6, "Rio", "YB", "1.6", FuelType.Petrol, 1.6, 123, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(6, "Ceed", "CD", "1.6", FuelType.Petrol, 1.6, 128, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(6, "Ceed SW", "CD", "1.5 T-GDI", FuelType.Petrol, 1.5, 160, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Wagon, 5, 5, "Comfort");
        AddVariant(6, "Cerato", "BD", "1.6", FuelType.Petrol, 1.6, 128, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(6, "Cerato", "BD", "2.0", FuelType.Petrol, 2.0, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(6, "K5", "DL3", "2.0", FuelType.Petrol, 2.0, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(6, "K5", "DL3", "2.5", FuelType.Petrol, 2.5, 194, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(6, "Stinger", "CK", "2.0 T-GDI", FuelType.Petrol, 2.0, 247, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Hatchback, 5, 5, "Premium");
        AddVariant(6, "Soul", "SK3", "1.6", FuelType.Petrol, 1.6, 123, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(6, "Seltos", "SP2", "1.6", FuelType.Petrol, 1.6, 123, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(6, "Seltos", "SP2", "2.0", FuelType.Petrol, 2.0, 149, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(6, "Sportage", "NQ5", "2.0", FuelType.Petrol, 2.0, 150, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(6, "Sportage", "NQ5", "1.6 T-GDI", FuelType.Petrol, 1.6, 180, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(6, "Sportage", "NQ5", "2.0 CRDi", FuelType.Diesel, 2.0, 186, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(6, "Sorento", "MQ4", "2.5", FuelType.Petrol, 2.5, 180, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Comfort");
        AddVariant(6, "Sorento", "MQ4", "2.2 CRDi", FuelType.Diesel, 2.2, 199, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(6, "Carnival", "KA4", "2.2 CRDi", FuelType.Diesel, 2.2, 199, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Minivan, 7, 5, "Premium");
        AddVariant(6, "EV6", "CV", "Electric", FuelType.Electric, 0.0, 229, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Suv, 5, 5, "Premium");

        // Volkswagen
        AddVariant(7, "Polo", "AW", "1.0 TSI 95", FuelType.Petrol, 1.0, 95, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(7, "Polo", "AW", "1.0 TSI 110", FuelType.Petrol, 1.0, 110, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(7, "Golf", "Mk8", "1.5 TSI", FuelType.Petrol, 1.5, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(7, "Golf", "Mk8", "2.0 TDI", FuelType.Diesel, 2.0, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(7, "Golf GTI", "Mk8", "2.0 TSI", FuelType.Petrol, 2.0, 245, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Premium");
        AddVariant(7, "Jetta", "A7", "1.4 TSI", FuelType.Petrol, 1.4, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(7, "Jetta", "A7", "1.6 MPI", FuelType.Petrol, 1.6, 110, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(7, "Passat", "B8", "1.5 TSI", FuelType.Petrol, 1.5, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(7, "Passat", "B8", "2.0 TDI", FuelType.Diesel, 2.0, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(7, "Passat Variant", "B8", "2.0 TSI", FuelType.Petrol, 2.0, 190, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Wagon, 5, 5, "Premium");
        AddVariant(7, "Arteon", "3H", "2.0 TSI", FuelType.Petrol, 2.0, 190, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Premium");
        AddVariant(7, "T-Roc", "A1", "1.5 TSI", FuelType.Petrol, 1.5, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(7, "Tiguan", "AD", "1.4 TSI", FuelType.Petrol, 1.4, 150, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(7, "Tiguan", "AD", "2.0 TSI", FuelType.Petrol, 2.0, 180, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(7, "Tiguan", "AD", "2.0 TDI", FuelType.Diesel, 2.0, 150, Transmission.Robot, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(7, "Touareg", "CR", "3.0 TSI", FuelType.Petrol, 3.0, 340, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(7, "Touareg", "CR", "3.0 TDI", FuelType.Diesel, 3.0, 286, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(7, "Teramont", "CA", "2.0 TSI", FuelType.Petrol, 2.0, 220, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(7, "ID.4", "E21", "Electric", FuelType.Electric, 0.0, 204, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(7, "Amarok", "2H", "3.0 TDI", FuelType.Diesel, 3.0, 224, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Pickup, 5, 4, "Comfort");

        // Ford
        AddVariant(8, "Fiesta", "Mk7", "1.0 EcoBoost 100", FuelType.Petrol, 1.0, 100, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(8, "Fiesta", "Mk7", "1.0 EcoBoost 125", FuelType.Petrol, 1.0, 125, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(8, "Focus", "Mk4", "1.0 EcoBoost", FuelType.Petrol, 1.0, 125, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(8, "Focus", "Mk4", "1.5 EcoBoost", FuelType.Petrol, 1.5, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(8, "Focus Wagon", "Mk4", "1.5 EcoBlue", FuelType.Diesel, 1.5, 120, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Wagon, 5, 5, "Comfort");
        AddVariant(8, "Focus ST", "Mk4", "2.3 EcoBoost", FuelType.Petrol, 2.3, 280, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Premium");
        AddVariant(8, "Mondeo", "Mk5", "2.0 EcoBlue", FuelType.Diesel, 2.0, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(8, "Mondeo", "Mk5", "2.0 Hybrid", FuelType.Hybrid, 2.0, 187, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(8, "Fusion", "CD391", "1.5 EcoBoost", FuelType.Petrol, 1.5, 181, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(8, "Fusion", "CD391", "2.5", FuelType.Petrol, 2.5, 175, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(8, "Mustang", "S550", "2.3 EcoBoost", FuelType.Petrol, 2.3, 290, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Coupe, 4, 2, "Premium");
        AddVariant(8, "Mustang GT", "S550", "5.0 V8", FuelType.Petrol, 5.0, 450, Transmission.Manual, Drivetrain.RearWheel, BodyType.Coupe, 4, 2, "Premium");
        AddVariant(8, "Puma", "J2K", "1.0 EcoBoost Hybrid", FuelType.Hybrid, 1.0, 125, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(8, "Kuga", "Mk3", "1.5 EcoBoost", FuelType.Petrol, 1.5, 150, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(8, "Kuga", "Mk3", "2.5 PHEV", FuelType.Hybrid, 2.5, 225, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(8, "Escape", "CX482", "2.0 EcoBoost", FuelType.Petrol, 2.0, 250, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(8, "Edge", "CD539", "2.0 EcoBoost", FuelType.Petrol, 2.0, 250, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(8, "Explorer", "U625", "2.3 EcoBoost", FuelType.Petrol, 2.3, 300, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(8, "Explorer ST", "U625", "3.0 EcoBoost", FuelType.Petrol, 3.0, 400, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(8, "Ranger", "T6", "2.0 EcoBlue", FuelType.Diesel, 2.0, 170, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Pickup, 5, 4, "Comfort");

        // Nissan
        AddVariant(9, "Micra", "K14", "1.0 IG-T", FuelType.Petrol, 1.0, 100, Transmission.Manual, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Standard");
        AddVariant(9, "Sunny", "N18", "1.6", FuelType.Petrol, 1.6, 118, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(9, "Sentra", "B18", "2.0", FuelType.Petrol, 2.0, 149, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(9, "Sentra", "B17", "1.6", FuelType.Petrol, 1.6, 117, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Standard");
        AddVariant(9, "Altima", "L34", "2.5", FuelType.Petrol, 2.5, 188, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(9, "Altima", "L34", "2.0 VC-Turbo", FuelType.Petrol, 2.0, 248, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(9, "Maxima", "A36", "3.5 V6", FuelType.Petrol, 3.5, 300, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(9, "Leaf", "ZE1", "Electric 40 kWh", FuelType.Electric, 0.0, 150, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(9, "Leaf", "ZE1", "Electric e+ 62 kWh", FuelType.Electric, 0.0, 217, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Premium");
        AddVariant(9, "Juke", "F16", "1.0 DIG-T", FuelType.Petrol, 1.0, 117, Transmission.Robot, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(9, "Kicks", "P15", "1.6", FuelType.Petrol, 1.6, 118, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(9, "Qashqai", "J11", "1.2 DIG-T", FuelType.Petrol, 1.2, 115, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Standard");
        AddVariant(9, "Qashqai", "J11", "2.0", FuelType.Petrol, 2.0, 144, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(9, "Qashqai", "J12", "1.3 DIG-T", FuelType.Petrol, 1.3, 158, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(9, "X-Trail", "T32", "2.0", FuelType.Petrol, 2.0, 144, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(9, "X-Trail", "T32", "2.5", FuelType.Petrol, 2.5, 171, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(9, "X-Trail", "T32", "1.6 dCi", FuelType.Diesel, 1.6, 130, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(9, "Pathfinder", "R53", "3.5 V6", FuelType.Petrol, 3.5, 284, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(9, "Patrol", "Y62", "5.6 V8", FuelType.Petrol, 5.6, 400, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(9, "Navara", "D23", "2.3 dCi", FuelType.Diesel, 2.3, 190, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Pickup, 5, 4, "Comfort");

        // Lexus
        AddVariant(10, "CT", "A10", "200h", FuelType.Hybrid, 1.8, 136, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Hatchback, 5, 5, "Comfort");
        AddVariant(10, "UX", "ZA10", "200", FuelType.Petrol, 2.0, 171, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(10, "UX", "ZA10", "250h", FuelType.Hybrid, 2.0, 184, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(10, "IS", "XE30", "300", FuelType.Petrol, 2.0, 245, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(10, "IS", "XE30", "300h", FuelType.Hybrid, 2.5, 223, Transmission.Variator, Drivetrain.RearWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(10, "IS", "XE30", "350", FuelType.Petrol, 3.5, 315, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(10, "ES", "XZ10", "250", FuelType.Petrol, 2.5, 200, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Comfort");
        AddVariant(10, "ES", "XZ10", "300h", FuelType.Hybrid, 2.5, 218, Transmission.Variator, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(10, "ES", "XZ10", "350", FuelType.Petrol, 3.5, 302, Transmission.Automatic, Drivetrain.FrontWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(10, "LS", "XF50", "500", FuelType.Petrol, 3.5, 421, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(10, "LS", "XF50", "500h", FuelType.Hybrid, 3.5, 359, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Sedan, 5, 4, "Premium");
        AddVariant(10, "RC", "XC10", "300", FuelType.Petrol, 2.0, 245, Transmission.Automatic, Drivetrain.RearWheel, BodyType.Coupe, 4, 2, "Premium");
        AddVariant(10, "NX", "AZ10", "200", FuelType.Petrol, 2.0, 150, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(10, "NX", "AZ10", "300", FuelType.Petrol, 2.0, 238, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(10, "NX", "AZ10", "300h", FuelType.Hybrid, 2.5, 197, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(10, "RX", "AL20", "300", FuelType.Petrol, 2.0, 238, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Comfort");
        AddVariant(10, "RX", "AL20", "350", FuelType.Petrol, 3.5, 300, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(10, "RX", "AL20", "450h", FuelType.Hybrid, 3.5, 313, Transmission.Variator, Drivetrain.AllWheel, BodyType.Suv, 5, 5, "Premium");
        AddVariant(10, "GX", "J150", "460", FuelType.Petrol, 4.6, 296, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
        AddVariant(10, "LX", "J200", "570", FuelType.Petrol, 5.7, 367, Transmission.Automatic, Drivetrain.AllWheel, BodyType.Suv, 7, 5, "Premium");
    }

    // 150 maşın. Random sabit ədədlə (2026) yaradılır ki, hər işə salanda eyni maşınlar alınsın.
    private void SeedCars()
    {
        var random = new Random(2026);

        var colors = new List<string> { "Ağ", "Qara", "Gümüşü", "Boz", "Göy", "Qırmızı", "Yaşıl", "Qəhvəyi" };
        var vinChars = "ABCDEFGHJKLMNPRSTUVWXYZ0123456789";

        for (int i = 1; i <= 150; i++)
        {
            // Təsadüfi variant seçirik
            var variant = CarVariants[random.Next(CarVariants.Count)];

            // Maşınların təxminən 60%-i işlənmişdir
            bool isUsed = random.Next(100) < 60;

            int year = 2026;
            if (isUsed)
            {
                year = random.Next(2019, 2026); // 2019 - 2025
            }
            int age = 2026 - year;

            // 17 simvolluq VIN kod
            string vin = "";
            for (int j = 0; j < 17; j++)
            {
                vin += vinChars[random.Next(vinChars.Length)];
            }

            // Yeni maşının təxmini qiyməti: at gücünə və markaya görə
            decimal newPrice = 12000 + variant.HorsePower * 110;
            if (variant.BrandId == 1 || variant.BrandId == 2 || variant.BrandId == 3 || variant.BrandId == 10)
            {
                newPrice = newPrice * 1.6m; // premium markalar
            }
            if (variant.Trim == "Premium")
            {
                newPrice = newPrice * 1.15m;
            }

            // Hər il maşın dəyərinin 8%-ni itirir
            decimal purchasePrice = newPrice * (1 - 0.08m * age);
            purchasePrice = Math.Round(purchasePrice / 100) * 100;

            decimal extraCosts = random.Next(5, 21) * 100; // 500 - 2000

            var car = new Car
            {
                Id = i,
                Vin = vin,
                CarVariantId = variant.Id,
                CarVariant = variant,
                Year = year,
                Color = colors[random.Next(colors.Count)],
                PurchasePrice = purchasePrice,
                ExtraCosts = extraCosts,
                IsUsed = isUsed
            };

            if (isUsed)
            {
                car.Mileage = age * random.Next(10000, 20001);
                car.PreviousOwnersCount = random.Next(1, 4);
                car.ConditionScore = random.Next(6, 11);
                car.RepairCost = random.Next(0, 16) * 100; // 0 - 1500

                if (random.Next(100) < 25)
                {
                    car.AccidentHistory = "Yüngül qəza, kuzov təmiri olunub";
                }
                else
                {
                    car.AccidentHistory = "Qəzasız";
                }

                car.Description = $"İşlənmiş, yürüş {car.Mileage} km";
            }
            else
            {
                car.Description = "Yeni, yürüşsüz";
            }

            // Satış qiyməti = maya dəyəri + 15%
            car.SalePrice = Math.Round(car.CostPrice * 1.15m / 100) * 100;

            // Status: əksəriyyəti vitrində, bir qismi anbarda və ya yolda
            int statusChance = random.Next(100);
            if (statusChance < 70)
            {
                car.Status = CarStatus.InShowroom;
            }
            else if (statusChance < 90)
            {
                car.Status = CarStatus.InStock;
            }
            else
            {
                car.Status = CarStatus.OnTheWay;
            }

            Cars.Add(car);
        }
    }
    
    
    
    
    
    
}