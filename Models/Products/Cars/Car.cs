namespace Carfinty.Models.Products.Cars;

public class Car
{
    public int Id { get; set; }
    public string Vin { get; set; } = "";
    public int CarVariantId { get; set; }
    public CarVariant? CarVariant { get; set; }   // marka, model, mühərrik, imkanlar buradadır
    public int Year { get; set; }
    public string Color { get; set; } = "";
    public string Description { get; set; } = "";
    
    
    // Qiymətlər
    public decimal PurchasePrice { get; set; }
    public decimal ExtraCosts { get; set; }
    public decimal SalePrice { get; set; }

    public CarStatus Status { get; set; }
    public bool IsUsed { get; set; }

    // Yalnız işlənmiş maşınlar üçün
    public int Mileage { get; set; }
    public int PreviousOwnersCount { get; set; }
    public string AccidentHistory { get; set; } = "";
    public int ConditionScore { get; set; }
    public decimal RepairCost { get; set; }

    // Maya dəyəri saxlanmır, hesablanır
    public decimal CostPrice
    {
        get { return PurchasePrice + ExtraCosts + RepairCost; }
    }

    public override string ToString()
    {
        
        return $"Id: {Id}, {CarVariant} ({Year}), Color: {Color}, SalePrice: {SalePrice}, Status: {Status}, IsUsed: {IsUsed}";
    }

    public void ShowInfo()
    {
        Console.WriteLine("Car Information: " + ToString());
    }
}
