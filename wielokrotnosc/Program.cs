using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace wielokrotnosc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sum(int limit)
            {
                int sum2 = 0;

                for(int i=0; i <= limit; i++)
                {
                    if(i % 3 == 0 || i % 5 == 0)
                    {
                        sum2 += i;
                    }
                }

                return sum2;
            }

            Console.WriteLine(sum(10));
            Console.WriteLine(sum(15));
            Console.WriteLine(sum(5));
        }
    }
}
