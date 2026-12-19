namespace Carfinty.Models.Products.Cars;

// Maşının şablonu: eyni variantdan olan bütün maşınlarda bu məlumatlar eynidir.
// Məsələn: Opel Astra J 1.3 CDI
public class CarVariant
{
    public int Id { get; set; }
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }
    public string Model { get; set; } = "";       // məsələn "Astra"
    public string Generation { get; set; } = "";  // məsələn "J"
    public string Trim { get; set; } = "";        // komplektasiya, məsələn "Cosmo"
    public BodyType BodyType { get; set; }
    public int SeatCount { get; set; }
    public int DoorCount { get; set; }

    // Texniki göstəricilər
    public string Engine { get; set; } = "";      // mühərrikin adı, məsələn "1.3 CDI"
    public FuelType FuelType { get; set; }
    public double EngineVolume { get; set; }      // litr, məsələn 1.3 (elektrikdə 0)
    public int HorsePower { get; set; }           // at gücü
    public Transmission Transmission { get; set; }
    public Drivetrain Drivetrain { get; set; }

    // Standart imkanlar: kondisioner, lyuk, dəri salon və s.
    public List<CarFeature> Features { get; set; } = new List<CarFeature>();

    public bool HasFeature(CarFeature feature)
    {
        return Features.Contains(feature);
    }

    public override string ToString()
    {
        return $"{Brand?.Name} {Model} {Generation} {Engine}";
    }

    public void ShowInfo()
    {
        Console.WriteLine("Car Variant Information: " + ToString());
    }
}
