using System;
using System.Globalization;

class Program
{

    static void Main()
    {
        Console.WriteLine("Введите значения a1, a2, a3, a4, a5 (через пробел):");
        string line = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(line))
        {
            Console.WriteLine("ERROR");
            return;
        }

        string[] input = line.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        if (input.Length < 5)
        {
            Console.WriteLine("ERROR");
            return;
        }

        if (!double.TryParse(input[0], NumberStyles.Any, CultureInfo.InvariantCulture, out double a1) ||
            !double.TryParse(input[1], NumberStyles.Any, CultureInfo.InvariantCulture, out double a2) ||
            !double.TryParse(input[2], NumberStyles.Any, CultureInfo.InvariantCulture, out double a3) ||
            !double.TryParse(input[3], NumberStyles.Any, CultureInfo.InvariantCulture, out double a4) ||
            !double.TryParse(input[4], NumberStyles.Any, CultureInfo.InvariantCulture, out double a5))
        {
            Console.WriteLine("ERROR");
            return;
        }

        if (a1 < 0 || a1 > 100000 ||
            a2 < 0 || a2 > 100000 ||
            a3 < 0 || a3 > 100000 ||
            a4 < 0 || a4 > 100000 ||
            a5 < 0 || a5 > 100000)
        {
            Console.WriteLine("ERROR");
            return;
        }

        double s;
        {
            
            double a = a1;

            
            double underRootS = a * a - a1;
            if (underRootS < 0)
            {
                Console.WriteLine("ERROR");
                return;
            }
            double sqrtValueS = Math.Sqrt(underRootS);

            
            double denominator1 = a3 - a5;
            if (Math.Abs(denominator1) < 1e-12)
            {
                Console.WriteLine("ERROR");
                return;
            }

          
            if (Math.Abs(a3) < 1e-12)
            {
                Console.WriteLine("ERROR");
                return;
            }

            s = sqrtValueS / denominator1 + a1 / a3;
        }

        double k;
        {
            
            double denominatorUnderRoot = 3.14 - a3;
            if (Math.Abs(denominatorUnderRoot) < 1e-12)
            {
                Console.WriteLine("ERROR");
                return;
            }

            
            double fractionUnderRoot = (a3 + a4) / denominatorUnderRoot;
            if (fractionUnderRoot < 0)
            {
                Console.WriteLine("ERROR");
                return;
            }
            double sqrtValueK = Math.Sqrt(fractionUnderRoot);

          
            double denominator2 = a2 - a5;
            if (Math.Abs(denominator2) < 1e-12)
            {
                Console.WriteLine("ERROR");
                return;
            }

            k = sqrtValueK * (1.0 / (denominator2 * denominator2));
        }

       
        Console.WriteLine(string.Format(CultureInfo.InvariantCulture, "{0:F1} {1:F1}", s, k));
    }
}