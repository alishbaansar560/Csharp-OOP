using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;

namespace lab_3_task_4
{
    internal class Program
    {
        public class BuySnack
        {
            public string Drinks;
            public string Sweets;
            public string Bakery;
            public string FastFood;
            // default
            public BuySnack()
            {
                Drinks = "";
                Sweets = "";
                Bakery = "";
                FastFood = "";

            }
            // parameterized
            public BuySnack(string d, string s, string b, string f)
            {

                Drinks = d;
                Sweets = s;
                Bakery = b;
                FastFood = f;

            }
            // for drinks
            public void ShowBuySnack(string d)
            {
                Console.WriteLine(Drinks);
            }
            // for drinls and sweets
            public void ShowBuySnack(string d, string s)
            {
                Console.WriteLine(Drinks);
                Console.WriteLine(Sweets);
            }
            // for drinls and sweets,bakery
            public void ShowBuySnack(string d, string s, string b)
            {
                Console.WriteLine(Drinks);

                Console.WriteLine(Sweets);

                Console.WriteLine(Bakery);
            }
            // for all
            public void ShowBuySnack(string d, string s, string b, string f)
            {
                Console.WriteLine(Drinks);
                Console.WriteLine(Sweets);

                Console.WriteLine(Bakery);
                Console.WriteLine(FastFood);
            }
            }
        class Test
        {
            static void Main(string[] args)
            {
                BuySnack t1=new BuySnack();
                t1.ShowBuySnack("d");
                t1.ShowBuySnack("d,s");
                t1.ShowBuySnack("d,s,b");
                t1.ShowBuySnack("d,s,b,f");

            }
        }
    }
}