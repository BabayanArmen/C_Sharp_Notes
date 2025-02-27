// ReSharper disable InvalidXmlDocComment

using System.Text;

namespace Trolsen;

public class Chapter3
{
    public void Run()
    {
        Console.WriteLine("chapter 3 starts");

        //// TYPES ////
        //bool Yes Boolean true or false Represents truth or falsity
        //sbyte No SByte –128 to 127 Signed 8 - bit number
        //byte Yes Byte 0 to 255 Unsigned 8 - bit number
        //short Yes Int16 –32,768 to 32,767 Signed 16 - bit number
        //ushort No UInt16 0 to 65,535 Unsigned 16 - bit number
        //int Yes Int32 –2,147,483,648 to 2,147,483,647 Signed 32 - bit number
        //uint No UInt32 0 to 4,294,967,295 Unsigned 32 - bit number
        //long Yes Int64 –9,223,372,036,854,775,808 to 9,223,372,036,854,775,807 Signed 64 - bit to number
        //ulong No UInt64 0 to 18,446,744,073,709,551,615 Unsigned 64 - bit number
        //char Yes Char U+0000 to U+ffff Single 16 - bit Unicode character
        //float Yes Single –3.4 1038 to + 3.4 1038 32 - bit floating - point number
        //double Yes Double ±5.0 10–324 to ±1.7 10308 64 - bit floating - point number
        //decimal Yes Decimal(–7.9 x 1028 to 7.9 x 1028) / (100 to 28) 128 - bit signed number
        //string Yes String Limited by system memory Represents a set of Unicode characters
        //object Yes Object Can store any data type in an object variable The base class of all types in the.NET universe


        // GetType();
        // Equals();
        // ToString();
        // HashCode;
        
        //// Number tyoes has MaxValue and MinValue properties, and doubles has also epsilone positivINifint NegativInfinit
        
        //// Chars has a few methods, for example
        ///  IsDigit() IsLetter(), IsWhiteSpace(), IsPunctuation() ...
        
         //// value parsing examples
         //// bool.Parse('True')
         /// int.Parse()
         /// Char.Parse()
         
         //// try parse ////
         /// instade of parsing we can you tryParse
         // bool.TryParse("True", out bool b);
        
         ///// variable declaration
         // string name = "John Blacksmith";
         //
         // //// default literal
         // bool isAdmin = default;
         // // Console.WriteLine(isAdmin); //// False
         // int somenumber = default;
         // // Console.WriteLine(somenumber);  //// 0
         //
         // //// Using Intrinsic Data Types and the new Operator
         // int x = new int();
         // Console.WriteLine(x); // 0

         //// ValueTypes is enurations or scructure, thay are not a classes
         
         // WorkingWithDateTime();

         WorkingWithStrings();
    }

    private void WorkingWithDateTime()
    {
        //// Using System.DateTime and System.TimeSpan (Updated 10.0)
        // DateTime dt = new DateTime(2020, 1, 1);
        // Console.WriteLine(dt); //// 1/1/2020 12:00:00 A
        // A DateTime in C# is an immutable
        // DateTime dt2 = dt.AddHours(3);
        // Console.WriteLine(dt2);
        //  
        // Console.WriteLine(dt2.IsDaylightSavingTime());  /// false
        // dt2.ToLocalTime();
        // Console.WriteLine(dt2.Kind);

        DateTime now = DateTime.Now;
        Console.WriteLine(now); //// 2/19/2025 4:50:53 PM

        // DateTime utcNow = DateTime.UtcNow;
        // Console.WriteLine(utcNow);


        // DateTime utcNow2 = DateTime.SpecifyKind(now, DateTimeKind.Utc);
        // Console.WriteLine(utcNow2.Kind); //// Utc

        DateTime x = now.ToUniversalTime();
        Console.WriteLine(x);  //// 2/19/2025 12:50:53 PM
        
        //////////////// TimeSpan ///////////
        TimeSpan timeSpan = now - x;
        // Console.WriteLine(timeSpan);
        // Console.WriteLine(timeSpan.Ticks);
        
        TimeSpan timeSpan2 = new TimeSpan(10, 10, 10);
        Console.WriteLine(timeSpan); // 04:00:00
        Console.WriteLine(timeSpan2.Subtract(new TimeSpan(0, 15,0))); //// 09:55:10
        
        string nowFormatedString = DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss");
        Console.WriteLine(nowFormatedString);
        
        ////// DateOnly adn TimeOnly //////
        DateOnly datOnly = new DateOnly(1, 1, 1);
        Console.WriteLine(datOnly);
        
        TimeOnly timeOnly = new TimeOnly(1, 1, 1);
        Console.WriteLine(timeOnly);
        
    }

    private void WorkingWithStrings()
    {
        string st1 = "abc";
        string st2 = "def";

        Console.WriteLine(st1.Length);
        
        Console.WriteLine(st1.CompareTo(st2));
        Console.WriteLine(string.Compare(st1, st2));

        Console.WriteLine(st1.Contains("a"));

        Console.WriteLine(st1.Equals(st2));

        // Console.WriteLine(st1.Format());

        //// strings are immutable
        string newstr2 =  st2.Insert(2, "H");
        Console.WriteLine(newstr2);

        Console.WriteLine(st2);
        string a = st2.PadLeft(10, 'k'); //// PadRight
        Console.WriteLine(a);

        Console.WriteLine(a);
        string aa = a.Remove(0, 5);
        Console.WriteLine(aa);

        string valodikName = "Valodik";
        string newValodikName = valodikName.Replace("k", "AHA");
        Console.WriteLine(newValodikName);

        string aaaa = "aaaaa";
        string bbbb = "bbbbb";

        string concat1 = aaaa + bbbb;
        Console.WriteLine($"concat1, {concat1}");
        Console.WriteLine("----");
        
        string concat2 = string.Concat(aaaa, "-", bbbb);
        Console.WriteLine($"concat2, {concat2}");
        Console.WriteLine("----");
        
        string[] words = { "aaaa", "bbbb" };
        string concat3 = string.Join("", words);
        Console.WriteLine($"concat3, {concat3}");
        Console.WriteLine("----");
        
        string concat4 = $"{aaaa + "miban" + bbbb}";
        Console.WriteLine($"concat4, {concat4}");
        Console.WriteLine("----");
        
        StringBuilder concat5 = new StringBuilder();
        concat5.Append(aaaa);
        concat5.Append(bbbb);
        Console.WriteLine($"concat5, {concat5}");

        string someString = "a, b, c, d, e, f, g";
        var someNewStringArray = someString.Split(",");
        foreach (var x in someNewStringArray) 
        {
            Console.WriteLine(x);
        }

        string someString2 = "abcdefg";
        var somenewArray = someString2.ToCharArray().ToArray();
        foreach (var f in somenewArray)
        {
            Console.WriteLine(f);
        }
        
        
        //// ToUpper() ToLower() Trim()


        Console.WriteLine("Valodik \n nor toxic valodik");
        Console.WriteLine("\a"); //// beep
        
        
        ////// verbatim string ////
        Console.WriteLine(@"C:\someFoler\someOtherFolder");

        string myVerbarimString = @"
        aaa bbb
            ccc ddd
        ";
        Console.WriteLine(myVerbarimString);

        Console.WriteLine(aaaa.Equals(bbbb));
        Console.WriteLine(aaaa.Equals(aaaa));
        Console.WriteLine("aaaa".Equals("aaaa"));

        Console.WriteLine("Finali fixed gitignore");
        
        ////// String Comparison Behavior

        string somestring = "some string";
        string asb = somestring.ToUpper();
        Console.WriteLine(asb);
        
        // TODO  if/else with Pattern Matching
        // Modifying String Comparison Behavior
        //
        // CurrentCulture
        //     CurrentCultureIgnoreCase
        // InvariantCulture
        //     InvariantCultureIgnoreCase
        // Ordinal
        //     OrdinalIgnoreCare


        //////////////////////// Narrowing and Widening Data Type Conversions //////////
        
        short num1 = 300;
        short num2 = 300;
        var num3 = num1 + num2;
        // short num3 = (short)(num1 + num2);
        // short num3 = Add(num1, num2);
        
        int num4 = 1;
        int num5 = 2;
        long num6 = num4 + num5;
        
        //////////////////////////// keyword checked ///////////////
        
        // byte b1 = 100;
        // byte b2 = 255;
        // byte b3 = (byte)(b1 + b2); //// outputs 94, data overflowing

        try
        {
            byte b1 = 100;
            byte b2 = 255;
            byte b3 = checked((byte)(b1 + b2));
            
            //// or checked on block scope
            // checked
            // {
            //     byte b1 = 100;
            //     byte b2 = 255;
            //     byte b3 = (byte)(b1 + b2); 
            // }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);            
        }
        
        ///// keyword unchecked do opposite action


        var xxxx = 8;
        xxxx = 5;
        Console.WriteLine(xxxx);
        
        
        
        // TODO  nayel pattern matching /// 166

        char c = 'f';
        if (c is >= 'a' and <= 'z' or >= 'A' and <= 'Z')
        {
            Console.WriteLine(c.ToString());
        }
        
        //// TODO nayel DayOfWeek
        //// Pattern Matching, type pattern

        string someResult1 = switchCaseMetod1(567);
        Console.WriteLine(someResult1);
        
        string someResult2 = switchCaeMethod2(10);
        Console.WriteLine(someResult1);
        
        string someResult3 = switchCaeMethod3("a", "b");
        Console.WriteLine(someResult3);


    }

    private short Add(short num1, short num2)
    {
        return (short)(num1 + num2);
    }

    private string switchCaseMetod1(int value)
    {
        switch (value)
        {
            case 5 :
                return "five";
                break;
            case 10 :
                return "ten";
                break;
            default:
                return "default";
        }
    }

    private string switchCaeMethod2(int value)
    {
        return value switch
        {
            1 => "one",
            10 => "ten",
            _ => "default",
        };
    }

    private string switchCaeMethod3(string a, string b)
    {
        return (a, b) switch
        {
            ("a", "b") => "a and b",
            ("c", "d") => "c  and d",
            (_, _) => "default"
        };
    }
}