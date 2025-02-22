using DelegatesAndEvents;

namespace Delegates_And_Events
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Delegates and events");

            //// Logger ////
            Logger logger = new Logger();
            logger.Log = (string message) => Console.WriteLine(message);
            logger.Run("Logger deleagte");

            MathAction mathAction = new MathAction();
            mathAction.CalculateAction = (int a, int b) => Console.WriteLine(a + b);
            mathAction.Calculate(1, 2);

            WhatEverIWant whatEverIWant = new WhatEverIWant();

            var result1 = whatEverIWant.DoIt("John Blacksmith", string (string name) => "Hello " + name + "," + " I Love You");
            Console.WriteLine(result1);

            var result2 = whatEverIWant.DoIt(125, bool (int a) => a < 500);
            Console.WriteLine(result2);

            var result3 = whatEverIWant.DoIt([1, 2, 3, 4, 5, 6, 7, 8], (List<int> list) =>
            {
                List<int> result = [];
                foreach (var i in list)
                {
                    if (i < 5)
                    {
                        result.Add((i));
                    }
                }
                return result;
            });

            foreach (var x in result3)
            {
                Console.WriteLine(x);
            }

        }
    }
}
