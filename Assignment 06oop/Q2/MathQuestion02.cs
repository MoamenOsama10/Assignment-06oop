using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_06oop.Q2
{
    public class MathQuestion02
    {
        public static int Add(int x, int y)
        {
            return x + y;
        }
        public static int Subtract(int x, int y)
        {
            return x - y;
        }
        public static int Multiply(int x, int y)
        {
            return x * y;
        }
        public static double divide(double x, double y)
        {
            if (y == 0)
            {
                return 0;
            }
            return x / y;
        }
    }
}
