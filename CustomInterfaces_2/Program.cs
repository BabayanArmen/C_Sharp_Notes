// See https://aka.ms/new-console-template for more information

using CustomInterfaces_2;

Console.WriteLine("Hello, World!");


ItypeOne t1 = new TypesImplementation();
t1.TypeOneCount = 5;

ItypeTwo t2 = new TypesImplementation();
t2.TypeTwoCount = 5;
// ClonableExample();
static void ClonableExample()
{
    string str = "Hello, World!";
    OperatingSystem os = Environment.OSVersion;

    CloneMe(str);
    CloneMe(os);

    static void CloneMe(ICloneable c)
    {
        object clonedObject = c.Clone();
        Console.WriteLine(clonedObject.GetType().Name);
    }
}