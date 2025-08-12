namespace Inheritance;

public class Employee
{
    protected int Age { get; set; }
    public string Name { get; set; }

    public Employee(string name, int age)
    {
        Name = name;
        Age = age;
    }
}