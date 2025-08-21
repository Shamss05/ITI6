using System;

namespace ITI6
{
    internal class Program
    {
        //ref-----------------------------------------------------------------
        static void withRef(double x, double y, ref double a, ref double b, ref double c, ref double d)
        {
            a = x + y;
            b = x - y;
            c = x * y;
            d = (y == 0) ? 0 : x / y;
        }

        //object--------------------------------------------------------------
        public class Results
        {
            public double a;
            public double b;
            public double c;
            public double d;
        }
        static Results withObject(double x, double y)
        {
            return new Results
            {
                a = x + y,
                b = x - y,
                c = x * y,
                d = (y == 0) ? 0 : x / y
            };
        }
        //array---------------------------------------------------------------
        static double[] withArray(double x, double y)
        {
            double[] res = new double[4];

            res[0] = x + y;                  
            res[1] = x - y;                  
            res[2] = x * y;                  
            res[3] = (y == 0) ? 0 : x / y;   

            return res;
        }
        //operator switch case------------------------------------------------         
        static double withSwitch(double x, double y, char op)
        {
            switch (op)
            {
                case '+':
                    return x + y;
                case '-':
                    return x - y;
                case '*':
                    return x * y;
                case '/':
                    return (y == 0) ? 0 : x / y; 
                default:
                    return 0; 
            }
        }
        //static field--------------------------------------------------------
        public static double a;
        public static double b;
        public static double c;
        public static double d;
        static void withStatic(double x, double y)
        {
            a = x + y;
            b = x - y;
            c = x * y;
            d = (y == 0) ? 0 : x / y; 
        }
        //out-----------------------------------------------------------------
        static void withOut(double x, double y, out double a, out double b, out double c, out double d)
        {
            a = x + y;
            b = x - y;
            c = x * y;
            d = (y == 0) ? 0 : x / y;
        }
        static void Main(string[] args)
        {
            double x = 20, y = 2;
            double a = 0, b = 0, c = 0, d = 0;

            //ref-----------------------------------------------------------------
            withRef(x, y, ref a, ref b, ref c, ref d);

            Console.WriteLine("---- ref ----");
            Console.WriteLine($"Sum: {a}");
            Console.WriteLine($"Difference: {b}");
            Console.WriteLine($"Product: {c}");
            Console.WriteLine($"Quotient: {d}");

            //object--------------------------------------------------------------
            Results results = withObject(x, y);

            Console.WriteLine("\n---- object ----");
            Console.WriteLine($"Sum: {results.a}");
            Console.WriteLine($"Difference: {results.b}");
            Console.WriteLine($"Product: {results.c}");
            Console.WriteLine($"Quotient: {results.d}");

            //array---------------------------------------------------------------
            double[] res = withArray(x,y);

            Console.WriteLine("\n---- array ----");
            Console.WriteLine($"Sum: {res[0]}");
            Console.WriteLine($"Difference: {res[1]}");
            Console.WriteLine($"Product: {res[2]}");
            Console.WriteLine($"Quotient: {res[3]}");

            //operator switch case------------------------------------------------         
            Console.WriteLine("\n---- switch ----");
            Console.WriteLine($"Sum: {withSwitch(x, y, '+')}");
            Console.WriteLine($"Difference: {withSwitch(x, y, '-')}");
            Console.WriteLine($"Product: {withSwitch(x, y, '*')}");
            Console.WriteLine($"Quotient: {withSwitch(x, y, '/')}");

            //static field--------------------------------------------------------
            withStatic(x, y);

            Console.WriteLine("\n---- static ----");
            Console.WriteLine($"Sum: {a}");
            Console.WriteLine($"Difference: {b}");
            Console.WriteLine($"Product: {c}");
            Console.WriteLine($"Quotient: {d}");

            //out-----------------------------------------------------------------
            withOut(x, y, out a, out b, out c, out d);

            Console.WriteLine("\n---- out ----");
            Console.WriteLine($"Sum: {a}");
            Console.WriteLine($"Difference: {b}");
            Console.WriteLine($"Product: {c}");
            Console.WriteLine($"Quotient: {d}");

        }
    }
}
