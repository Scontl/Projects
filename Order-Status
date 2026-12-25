using System.Net.NetworkInformation;

enum OrderStatus { New, Paid, Shipped, Delivered, Cancelled }

class Order
{
    public int Id { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.New;

    public void NextStatus()
    {
        switch (Status)
        {
            case OrderStatus.New:
                Status = OrderStatus.Paid;
                break;
            case OrderStatus.Paid:
                Status = OrderStatus.Shipped;
                break;
            case OrderStatus.Shipped:
                Status = OrderStatus.Delivered;
                break;
            default:
                Console.WriteLine("Дальше нельзя");
                break;

        }
    }

    public void Cancel()
    {
        switch (Status)
        {
            case OrderStatus.New:
            case OrderStatus.Paid:
                Status = OrderStatus.Cancelled;
                break;
            default:
                Console.WriteLine("Дальше нельзя отменить");
                break;
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        Order o1 = new Order();
        for (int i = 0; i < 5; i++)
        {
            o1.NextStatus();
            Console.WriteLine(o1.Status);
        }

        Order o2 = new Order();
        for (int i = 0; i < 2; i++)
        {
            o2.NextStatus();
            Console.WriteLine(o2.Status);
            o2.Cancel();
            Console.WriteLine(o2.Status);
        }

        Order o3 = new Order();
        for (int i = 0; i < 1; i++)
        {
            o3.Cancel();
            Console.WriteLine(o3.Status);
        }

        foreach (OrderStatus s in Enum.GetValues<OrderStatus>())
            Console.WriteLine($"{(int)s} - {s}");
    }
}
