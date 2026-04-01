namespace Domain.Modelse;

public class Order
{
    public int Id {get;set;}
    public int CustomerId{get;set;}
    public string CustomerName { get; set; }="";
    public decimal Amount{get;set;}
    public DateTime  CreatedAt{get;set;}
}
