using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public static class Converter
    {
        public static int Do(float x)
        {
            if (x >= 100.7)
                return 1000;
            if (x > 0 && x < 100.7)
                return (int)x;
            if (x == 0)
                throw new ArgumentException("Число не может быть 0");
            if (x >= -30.5 && x < 0)
                return (int)x - 5;
            if (x < -30.5)
                return -2000;
            throw new ArgumentException();
        }
    }
}
