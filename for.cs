using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp9
{
    internal class Program
    {
       static void tosk5()
        {
            int passed3 = 0;
            bool litersmin1 = false;
            double total = 0;
            for (int i = 1; i <= 7; i++)
            {
                Console.WriteLine("Write how many liters you will drink on day " + i);
                double liters = double.Parse(Console.ReadLine());
                total += liters;
                if (liters <= 1)
                    litersmin1 = true;
                if (liters > 3)
                    passed3 = passed3 + 1;
            }
            Console.WriteLine("The total is " + total);
            Console.WriteLine("Is there a day when you drank less than one liter?" + litersmin1);
            Console.WriteLine("The number of days that you fast three liters is" + passed3);
        }
        static void task7()
        {
            double total=0;
            int tempmax = 0;
            int tempmin=0;
            int temp=0;
            bool temp40 = false;
            Console.WriteLine("Enter 10 daily temperatures");
            for (int i=0; i<10;i++)
            {
                temp = int.Parse(Console.ReadLine());
                total = total + temp;
                if (i==0 || temp < tempmin)
                   tempmin = temp;
                if (i == 0 || temp > tempmax)
                    tempmax= temp;
                if (temp > 40)
                    temp40= true;
            }
            total = total / 10;
            Console.WriteLine("The averge is "+total);
            Console.WriteLine("The min temp is " + tempmin + "and the max " + tempmax);
            Console.WriteLine("If there is a day over 40?"+temp40);
        }
        static void Main(string[] args)
        {
           //tosk5 ();
           task7();
        }
    }
}
