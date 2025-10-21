using System;
namespace krelik;
class Program
{
    static void Main()
    {
       
        while (true)
        {
            try
            {


                Console.WriteLine("input 2 numbers");
                int n1 = int.Parse(Console.ReadLine());
                int n2 = int.Parse(Console.ReadLine());
                int x = n1 + n2;
                Console.WriteLine("n1 + n2 = " + x);
                break;

            }
            catch (FormatException)
            {
                Console.WriteLine("please try again");
            }
        }
        
    }
    }