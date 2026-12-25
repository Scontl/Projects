interface IPayment
{
    void Pay(decimal amount);
}

interface IRefundable
{
    void Refund(decimal amount);
}

class CashPayment : IPayment
{
    public void Pay(decimal amount) => Console.WriteLine($"Наличные: {amount:F2}");
}

class CardPayment : IPayment, IRefundable
{
    public void Pay(decimal amount) => Console.WriteLine($"Карта: {amount * 1.02m:F2}");
    public void Refund(decimal amount) => Console.WriteLine($"Возврат на карту: {amount:F2}");
}

class CryptoPayment : IPayment, IRefundable
{
    public void Pay(decimal amount) => Console.WriteLine($"Криптовалюта: {amount * 1.01m:F2}");
    public void Refund(decimal amount) => Console.WriteLine($"Возврат криптовалюты: {amount:F2}");
}

class Program
{
    static void Main(string[] args)
    {
        List<IPayment> payments = new List<IPayment>
        {
            new CashPayment(),
            new CardPayment(),
            new CryptoPayment()
        };

        foreach (IPayment payment in payments)
        {
            payment.Pay(1_000m);

            if (payment is IRefundable r)
            {
                r.Refund(500m);
            }
        }
    }
}
