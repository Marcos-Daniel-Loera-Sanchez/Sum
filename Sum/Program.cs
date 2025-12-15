using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace Sum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = { 1, 2, 3, 4, 5 };
            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            Console.WriteLine("Result: "+sum);
            int[] numbers2 = {1,2,3,4,5};
            int sum2 = plus(numbers2, numbers.Length);
            Console.WriteLine("Result2: " + sum2);
        }
        static int plus(int[] arr,int n)
        {
            if (n==0)
            return 0;
            return plus(arr,n - 1) + arr[n -1];
            
        }
    }
}
