namespace Trolsen;

public class Chapter5
{
    public void Run()
    {
        // Console.WriteLine("Chapter5");
        
        Console.WriteLine(SomeStaticClass.name);
        var staticClass = new SomeStaticClass();
        Console.WriteLine(staticClass.getAge());
        
        var x = new SomeClass1();
        x.Log();
        
        var y = new SomeClass1("aaaa");
        y.Log();

        Console.WriteLine(SomeStaticClass.name);
        
        ///// Understanding the Role of Inheritance 262
    }
}

class SomeClass1
{
    public string title;

    public static string someValue = "some value";
    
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


class SomeStaticClass
{
    public static string name = "John";

    public int age = 20;

    public int getAge()
    {
        return age;
    }

    public string getName()
    {
        return name;
    }
}