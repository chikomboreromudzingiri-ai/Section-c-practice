using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Section_c_practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(" ======== Gym Membership Calculator ========");
            Console.WriteLine("1. Basic - R299/month");
            Console.WriteLine("2. Premium - R499/month");
            Console.WriteLine("3. Student - R199/month");
            Console.WriteLine("4. Exit...");


           


            Showmenu();



            Console.WriteLine("Press any key to exit...");
            Console.ReadLine();
        }

        private static void Showmenu()
        {
            
            decimal mBasic = 299m;
            decimal mPremium = 499m;
            decimal mStudent = 199m;
            decimal dTotal=1;
            

            Console.WriteLine();
            Console.Write("Which Membership do you choose: ");
            int iChoice = int.Parse(Console.ReadLine());

            Console.Write("Enter the Number of months :");
            int iMonths = int.Parse(Console.ReadLine());

            switch (iChoice)
            {
                case 1:
                    Console.WriteLine("1. Basic - R299/month");
                    dTotal = mBasic * iMonths;
                    break;
                case 2:
                    Console.WriteLine("2. Premium - R499/month");
                    dTotal = mPremium * iMonths;
                    break;
                case 3:
                    Console.WriteLine("3. Student - R199/month");
                    dTotal = mStudent * iMonths;
                    break;
                case 4:
                    Console.WriteLine("4. Exit...");
                    break;



                default:
                    Console.WriteLine("Invalid Input");
                    break;
            }


            Console.WriteLine();
            Console.WriteLine("Your TotalCost is: "+dTotal.ToString("C"));
            
        }
    }
}
