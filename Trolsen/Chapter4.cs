namespace Trolsen;

public class Chapter4
{
    public void Run()
    {
        Console.WriteLine("chanpter 4");

        // int[] numbers = new int[3];
        // numbers[0] = 1;
        // numbers[1] = 2;
        // numbers[2] = 3;
        //
        // foreach (int number in numbers)
        // {
        //     Console.WriteLine(number);
        // }
        //
        // string[] names = new string[3];
        // names[0] = "Alex";
        // names[1] = "Bob";
        // names[2] = "Jack";
        //
        // foreach (string name in names)
        // {
        //     Console.WriteLine(name);
        // }
        //
        // ////  Array Initialization Syntax
        // string[] stringsArray1 = new string[] { "aaaa", "bbbb", "cccc" };
        //
        // bool[] boolArray = { true, false, true };
        //
        // int[] intArray = new int[3] { 1, 2, 3 };
        //
        // for (int i = 0; i < intArray.Length; i++)
        // {
        //     Console.WriteLine(intArray[i]);
        // }
        //
        // int[] nums = [1, 2, 3];
        //
        // foreach (var num in nums)
        // {
        //     Console.WriteLine(num);
        // }
        //
        // var implicitArray = new int[] { 1, 2, 3 };
        //
        // int x = 10;
        // Console.WriteLine(x.GetType());

        // RectangularMulitdimentionalArray();
        // JaggedMultidimentionalArray();
        
        // Clear()
        //      This static method sets a range of elements in the array to empty values (0 for numbers, 
        //      null for object references, false for Booleans).
        // CopyTo()
        //      This method is used to copy elements from the source array into the destination array.
        // Length
        //      This property returns the number of items within the array.
        // Rank
        //      This property returns the number of dimensions of the current array.
        // Reverse()
        //      This static method reverses the contents of a one-dimensional array.
        // Sort()
        //      This static method sorts a one-dimensional array of intrinsic types. If the elements in 
        //      the array implement the IComparer interface, you can also sort your custom types (see 
        //      Chapters 8 and 10).

        var copyFrom = new string[]{"first", "second", "third"};
        // var copyTo = new string[3];
        // copyFrom.CopyTo(copyTo, 0);
        // foreach (var varable in copyTo)
        // {
        //     Console.WriteLine(varable);
        // }

        var reversedArray = copyFrom.Reverse();
        
        //// TODO
        /// ինչի համար են զանգվածներում Index, Range
        /// example
        /// Index idx = ^i;  //// Index can not be 0
        /// Range = 0..2;

        // int[] someArrayRangeExample = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        // Range r = 1..4;
        // foreach (var someId in someArrayRangeExample[r])
        // {
        //     Console.WriteLine(someId);
        // }

        // Index idx1 = 0;
        // Index idx2 = 0;
        // Range r2 = idx1..idx2;
        //
        // int[] someArrayRangeExample2 = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
        //
        // int[] aaa = someArrayRangeExample2[..];
        // int[] bbb = someArrayRangeExample2[0..^0];
        // int[] cccc = someArrayRangeExample2[0..9];
        
        //// TODO The index from end operator (^) specifies that the index is relative to the end of the sequence.
        //// what is this

        // int[] foo = [1, 2,3];
        // var foo = new int[] { 1, 2, 3 }; ///// var ի հետ անպայման պետք է new գրվի
        // int[] foo = new int[] { 1, 2, 3 };
        // int[] foo = { 1, 2, 3 };
        // foreach (var VARIABLE in foo)
        // {
        //     Console.WriteLine(VARIABLE);
        // }
        
        //////////////////////////////////// Undeerstanding Methods ////////////////////
        int addRes = AddExpression(2, 3);
        Console.WriteLine(addRes);
        //// inner functions-methods
        
        //////// Method Parametrs /////////
        int x = 3, y = 4;
        Console.WriteLine("Before call: X - {0}. Y - {1}", x, y);
        Console.WriteLine("Answer is : {0}", NoModifier(x, y));
        Console.WriteLine("After call: X - {0}. Y - {1}", x, y);

        int sum;
        OutModifier(1, 2, out sum);
        Console.WriteLine(sum);
        
        OutModifier(2, 3, out int sum2);
        Console.WriteLine(sum2);

        MultipleOutParamert(out int xx, out string name, out bool c);
        Console.WriteLine(xx);
        Console.WriteLine(name);
        Console.WriteLine(c);

        double av1 = CalculateAvarage(1.2, 2.2, 3.3);
        Console.WriteLine(av1);

        double[] data = { 1.1, 2.2, 3.3, 4.4 };
        double av2 = CalculateAvarage(data);
        Console.WriteLine(av2);

        DefaultValueArgument("aaa");
        DefaultValueArgument("aaa", "bbb");
        ////// One important thing to be aware of is that the value assigned to an optional parameter must be known 
        //// at compile time and cannot be resolved at runtime

        NamedArgumentsMethod(name: "Andrew", isAdmin: false);
        NamedArgumentsMethod(isAdmin: true, name: "John");
        
        ///// params y misht petq a lini argumentneri verjum
        /// cankali chi ogtagorcel named u positinoed argumentener mi tex
        
        //// method overloading i jamanak chi kareli haytararel metodner voronc argumentenry kunenan mekic avel modifikator. in int kam ref int kam sra nman baner
        /// bajc ete meiajn mek metod a unenum mekic avel modifikator, da tuylateri a

        
        ////// null checking anelu tarberak e da anel exception qcelu jamanak
        /// ArgumentNullException.ThrowIfNull(message)
        
        
        SomeEnum enumvalue = SomeEnum.A;
        // Console.WriteLine(enumvalue);
        Console.WriteLine(SomeEnum.A);
        // Console.WriteLine(SomeEnum(enumvalue));
        // Console.WriteLine((int)SomeEnum.B == 2);

        int value = 1;
        Console.WriteLine(value == (int)SomeEnum.A);

        Console.WriteLine((enumvalue | SomeEnum.B) == enumvalue);

        // Console.WriteLine((true || false) == true);
        
        
        /// TODO
        /// ay sa anhaskanali e inch hamar e petq
        /// ContactPreferenceEnum emailAndPhone = ContactPreferenceEnum.Email | 
        // ContactPreferenceEnum.Phone;
        // This allows you to check if one of the values exists in the combined value. For example, if you want to 
        //     check to see which ContactPreference value is in emailAndPhone variable, you can use the following code:
        // Console.WriteLine("None? {0}", (emailAndPhone | ContactPreferenceEnum.None) == emailAndPhone);
        // Console.WriteLine("Email? {0}", (emailAndPhone | ContactPreferenceEnum.Email) == emailAndPhone);
        // Console.WriteLine("Phone? {0}", (emailAndPhone | ContactPreferenceEnum.Phone) == emailAndPhone);
        // Console.WriteLine("Text? {0}", (emailAndPhone | ContactPreferenceEnum.Text) == emailAndPhone);


        /////////////////////////////// STRUCTS ////////////////////////////////

        Point point;
        point.x = 10;
        point.y = 20;
        point.Display();
        point.Increment();
        point.Display();
        point.Decrement();
        point.Display();
        
        //// you can create structure variables using the C# new keyword, which will invoke the structure’s default constructor
        /// default constructor sets default value for every filed in the struct

        Point point2 = new Point();
        point2.Display();

        PointWithConstructor point3 = new PointWithConstructor(1, 2);
        point3.Display();
        
        //// now it is possible to declate parametrless contructor in structs
        // public Point()
        // {
        //     x = 0;
        //     y = 0;
        // }
        
        //// it is also possible to intilize filedts in declaration
        /// public int x = 10;
        /// With this update, the parameterless constructor no longer needs to initialize the X and Y fields:
        
        
        ////////////////////// read only structs ///////////////////////////////////////
        //// declared ReadOnlyePoint code bellow
        
        //// you can declare individual fields of a struct as readonly
        /// The readonly modifier can be applied to methods, properties, and property accessors

        
        // TODO 
        /// Using ref Structs ???? why ? how?  nayel
        
        ///////////////////////////// Understanding Value Types and Reference Types ///////////////// 217
        
        //// Understanding C# Nullable Types //// 224
        
        //// TODO
        /// inch a annotations y?
        //// inchu ete inchvor class i method veradardznum a int, et veradardzrac int y uni Value  HasValue, isk sovorakan int chuni?
        
        /////////////////// Understanding Tuples (New/Updated 7.0)

        (int, string) someTupple1 = (2, "sas");
        Console.WriteLine(someTupple1.Item1);
        Console.WriteLine(someTupple1.Item2);

        (int age, string name) someTupple2 = (23, "John");
        Console.WriteLine(someTupple2.age);
        Console.WriteLine(someTupple2.name);
        
        var someTupple3 = (age: 23, name: "John");
        Console.WriteLine(someTupple3.age);
        Console.WriteLine(someTupple3.name);

        someTupple3.name = "Smith";
        Console.WriteLine(someTupple3.name);
        
        var someTupple4 = new {Name = "John", Age = 23};
        Console.WriteLine(someTupple4.Name);
        Console.WriteLine(someTupple4.Age);
        
        ///// tuple comparation
        (int a, int b) t1 = (1, 2);
        (long addRes, long b) t2 = (1, 2);
        Console.WriteLine(t1 == t2);  //// true
        
        ///// method with ref , just to remember
        int xxxx = 5;
        SomeMethodWithRefParam(ref xxxx);
        Console.WriteLine(xxxx);
        
        SomeMethodWithOutputs(out int a, out int b, out bool cc);
        Console.WriteLine(a);
        Console.WriteLine(b);
        Console.WriteLine(cc);

        var res = ReturningTupple();
        Console.WriteLine(res.a);
        Console.WriteLine(res.b);

        ///// it is also possible to use placeholders in tupple   page 235

        var tuppleSwithRes = TuppleSwitch(1, 2);
        Console.WriteLine(tuppleSwithRes);

    }

    private void SomeMethodWithRefParam(ref int aaaa)
    {
        aaaa = 10;
    }

    private bool TuppleSwitch(int a, int b)
    {
        return (a, b) switch
        {
            (1, 2) => true,
            (2, 3) => false,
            (_, _) => false,
        };
    }

    private (int a, int b) ReturningTupple()
    {
        return (1, 2);
    }

    private int AddExpression(int x, int y) => x + y;

    private int NoModifier(int x, int y)
    {
        int ans = x + y;
        x = 10000;
        y = 88888;
        return ans;
    }

    private void OutModifier(int x, int y, out int sum)
    {
        sum = x + y;
    }

    private void MultipleOutParamert(out int xx, out string name, out bool c)
    {
        xx = 5;
        name = "John";
        c = true;
    }

    private double CalculateAvarage(params double[] values)
    {
        double sum = 0;
        if (values.Length == 0)
        {
            return sum;
        }

        for (int i = 0; i < values.Length; i++)
        {
            sum = sum + values[i];
        }

        return sum/values.Length;
    }

    private void DefaultValueArgument(string a, string b = "b")
    {
        Console.WriteLine(a);
        Console.WriteLine(b);
    }

    private void NamedArgumentsMethod(string name, bool isAdmin)
    {
        Console.WriteLine(name);
        Console.WriteLine(isAdmin);
    }
    
    

    private void RectangularMulitdimentionalArray()
    {
        int[,] myMartix = new int[3, 4];

        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 4; j++)
            {
                myMartix[i, j] = i * j;
            }
        }

        for (int i = 0; i < myMartix.GetLength(0); i++)
        {
            for (int j = 0; j < myMartix.GetLength(1); j++)
            {
                Console.Write(myMartix[i, j]);
            }
            Console.WriteLine();
        }
    }

    private void JaggedMultidimentionalArray()
    {
        int[][] jaggedArray = new int[5][];
        for (int i = 0; i < jaggedArray.Length; i++)
        {
            jaggedArray[i] = new int[i + 3];
            for (int j = 0; j < jaggedArray[i].Length; j++)
            {
                jaggedArray[i][j] = i + j;
            }
        }

        for (int i = 0; i < jaggedArray.Length; i++)
        {
            for (int j = 0; j < jaggedArray[i].Length; j++)
            {
                Console.Write(jaggedArray[i][j]);
            }
            Console.WriteLine();
        }
    }

    private int Add(int a, int b)
    {
        return a + b;
    }

    private double Add(double a, double b)
    {
        return a + b;
    }

    private void SomeMethodWithOutputs(out int a, out int b, out bool cc)
    {
        a = 1;
        b = 2;
        cc = true;
    }
    
}

enum SomeEnum
{
    A = 1,
    B = 2,
    C = 3
}

struct Point
{
    public int x;
    public int y;

    public void Increment()
    {
        x++;
        y++;
    }

    public void Decrement()
    {
        x--;
        y--;
    }

    public void Display()
    {
        Console.WriteLine("x = {0}, y = {1}", x, y);
    }
}

struct PointWithConstructor()
{
    public int x;
    public int y;

    public PointWithConstructor(int xPos, int yPos) : this()
    {
        x = xPos;
        y = yPos;
    }

    public void Display()
    {
        Console.WriteLine("x = {0}, y = {1}", x, y);
    }
}

readonly struct ReadOnlyePoint
{ 
    public int X { get; }
    public int Y { get; }

    public void Display()
    {
        Console.WriteLine("x = {0}, y = {1}", X, Y);
    }

    public ReadOnlyePoint(int xPos, int yPos)
    {
        X = xPos;
        Y = yPos;
    }

}