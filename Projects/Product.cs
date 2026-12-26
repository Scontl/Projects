while (true)
{
    try
    {
        Console.Write("Цена: ");
        decimal price = decimal.Parse(Console.ReadLine());

        Product p = new Product("Чай", price);
        p.Show();
        break;
    }
    catch (FormatException)
    {
        Console.WriteLine("Нужно ввести число");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine(ex.Message);
    }
    finally
    {
        Console.WriteLine("Операция завершена");
    }
}

class Product
{
    private string name;
    private decimal price;

    public Product(string name, decimal price)
    {
        this.name = name;
        Price = price;
    }

    public decimal Price
    {
        get { return price; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Цена должна быть положительной");
            price = value;
        }
    }

    public void Show()
    {
        Console.WriteLine($"Товар: {name}, Цена: {price} руб.");
    }
}
