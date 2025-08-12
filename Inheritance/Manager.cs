namespace Inheritance;

public class Manager : Employee
{
    public int StockOptions { get; set; }

    public Manager(string name, int age, int salesNumber) : base(name, age)
    {
        StockOptions = salesNumber;
    }
}