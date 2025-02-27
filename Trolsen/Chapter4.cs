namespace Trolsen;

public class Chapter4
{
    public void Run()
    {
        Console.WriteLine("chanpter 4");

        int[] numbers = new int[3];
        numbers[0] = 1;
        numbers[1] = 2;
        numbers[2] = 3;

        foreach (int number in numbers)
        {
            Console.WriteLine(number);
        }

        string[] names = new string[3];
        names[0] = "Alex";
        names[1] = "Bob";
        names[2] = "Jack";

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }

        ////  Array Initialization Syntax
        string[] stringsArray1 = new string[] { "aaaa", "bbbb", "cccc" };

        bool[] boolArray = { true, false, true };

        int[] intArray = new int[3] { 1, 2, 3 };

        for (int i = 0; i < intArray.Length; i++)
        {
            Console.WriteLine(intArray[i]);
        }

        int[] nums = [1, 2, 3];

        foreach (var num in nums)
        {
            Console.WriteLine(num);
        }

        var implicitArray = new int[] { 1, 2, 3 };

        int x = 10;
        Console.WriteLine(x.GetType());


    }
}