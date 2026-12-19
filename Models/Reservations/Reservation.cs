namespace Carfinty.Models.Reservations;

public class Reservation
{
    public long Id  { get; set; }
    public int CarId { get; set; }
    public int BuyerId { get; set; }
    public int SellerId { get; set; }
    
    public decimal DepositAmount { get; set; }
    
    public DateTime StartDate { get; set; }
    public DateTime ExpireDate { get; set; }
    
    public DateTime CreateAt { get; set; }
}