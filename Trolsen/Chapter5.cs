namespace Trolsen;

public class Chapter5
{
    public void Run()
    {
        // Console.WriteLine("Chapter5");
        
        Console.WriteLine(SomeStaticClass.name);
        //// Console.WriteLine(SomeStaticClass.getName()); this gives error
         var staticClass = new SomeStaticClass();
        Console.WriteLine(staticClass.getAge());
        
        var x = new SomeClass1();
        x.Log();
        
        var y = new SomeClass1("aaaa");
        y.Log();

        Console.WriteLine(SomeStaticClass.name);
        
        ///// Understanding the Role of Inheritance 262

        var p1 = new Person();
        Console.WriteLine(p1.name);
        
        var p2 = new Person("Andrew");
        Console.WriteLine(p2.name);
        
        var p3 = new Person("SomeName", out bool xxxx);
        Console.WriteLine(xxxx);


        var x1 = new SomeClass();
        x1.Name = "Andrew";
        Console.WriteLine(x1.Name);
        
        var x2 = new SomeClass() { Name = "Andrew" };
        Console.WriteLine(x2.Name);
        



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


class Person
{
    public string name = "asdasdasd";
    
    public Person() {}

    public Person(string n)
    {
        name = n;
    }

    public Person(string n, out bool xxxx)
    {
        name = n;
        
        //// some logic
        xxxx = true;
    }
}

class SomeClass
{
    public string Name {get; set;}
    
    public SomeClass() {}

    public SomeClass(string name)
    {
        Name = name;
    }
}