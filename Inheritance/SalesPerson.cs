namespace Inheritance;

public class SalesPerson : Employee
{
    public int SalesNumber { get; set; }

    public SalesPerson(string name, int age, int salesNumber) : base(name, age)
    {
        SalesNumber = salesNumber;
    }
}