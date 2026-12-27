namespace CSharpBasicsAssignment;

// class = reference type (the object lives on the heap)
public class Order
{
    public int OrderId;
    public string CustomerName = "";
    public int Quantity;
    public decimal UnitPrice;
    public decimal TotalPrice;
    public bool IsPaid;
    public double DiscountPercent;
    public string ShippingCity = "";
    public char Priority;      // 'H', 'M' or 'L'
    public long ItemCode;

    public void CalculateTotal()
    {
        // double, so we cast it to decimal
        TotalPrice = Quantity * UnitPrice * (1 - (decimal)DiscountPercent / 100);
    }

    public void PrintSummary()
    {
        Console.WriteLine($"Order {OrderId} | {CustomerName} | Total: {TotalPrice} | Paid: {IsPaid}");
    }
}
