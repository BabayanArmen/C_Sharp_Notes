namespace Trolsen;

public class Chapter5
{
    public void Run()
    {
        // Console.WriteLine("Chapter5");
        
        var x = new SomeClass1();
        x.Log();

        var y = new SomeClass1("aaaa");
        y.Log();
    }
}

class SomeClass1
{
    public string title;
    
    public SomeClass1()
    {
        
    }

    public SomeClass1(string x)
    {
        title = x;
    }

    public void Log()
    {
        Console.WriteLine(title);
    }
    
    
}