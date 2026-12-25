using System;

class Employee
{
    private string name;
    private decimal salary;

    public string Name => name;

    public Employee(string name, decimal salary)
    {
        this.name = name;
        this.salary = salary;

        Console.WriteLine("Создан сотрудник");
    }

    public virtual decimal CalculatePay()
    {
        return salary;
    }
}

class Manager : Employee
{
    private int teamSize;

    public Manager(string name, decimal salary, int teamSize) : base(name, salary)
    {
        this.teamSize = teamSize;
        Console.WriteLine("Создан менеджер");
    }

    public override decimal CalculatePay()
    {
        return base.CalculatePay() + teamSize * 1000;
    }
}

class Developer : Employee
{
    private decimal bonus;

    public Developer(string name, decimal salary, decimal bonus) : base(name, salary)
    {
        this.bonus = bonus;
        Console.WriteLine("Создан разработчик");
    }

    public override decimal CalculatePay()
    {
        return base.CalculatePay() + bonus;
    }
}

class Program
{
    static void Main(string[] args)
    {
        Employee[] employees = new Employee[]
        {
            new Employee("Анна", 50000),
            new Manager("Игорь", 70000, 5),
            new Developer("Сергей", 60000, 10000)
        };

        foreach (Employee employee in employees)
        {
            Console.WriteLine($"{employee.Name}: {employee.CalculatePay()}");
        }
    }
}
