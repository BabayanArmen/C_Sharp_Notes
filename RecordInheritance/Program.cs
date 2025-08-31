
// See https://aka.ms/new-console-template for more information

Console.WriteLine("Hello, World!");

Human h = new Man();
h.Name = "John";
// h.Age = 25; this will throw an error

// var z = new Z();
// z.DoSomthing();

abstract class X
{
    public abstract void DoSomthing();

    public virtual void Aha()
    {
        Console.WriteLine("AHA");
    }
}

class  Z : X
{
    public override void DoSomthing()
    {
        Console.WriteLine("do something");
    }

    public override void Aha()
    {
        Console.WriteLine("Aha");
    }
}


class Human
{
    public string? Name { get; set; }    
}

class Man: Human
{
    public int? Age { get; set; }
}