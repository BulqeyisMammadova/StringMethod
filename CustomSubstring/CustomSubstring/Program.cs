using System;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;

namespace CustomSubstring
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //OverLoad_1
            #region
            //static void CustomSubstring()
            //{
            //    string custom = Console.ReadLine();
            //    string newCustom = "";
            //    int count = custom.Length;
            //    Console.WriteLine($"Enter to index(0-{count - 1})");
            //    int index = int.Parse(Console.ReadLine());



            //    while (index > custom.Length)
            //    {
            //        Console.WriteLine($"Enter to number(0-{count - 1})");
            //        index = int.Parse(Console.ReadLine());
            //    }


            //    for (int i = 0; i < custom.Length; i++)
            //    {

            //        if (i >= index && i < count)
            //        {
            //            newCustom += custom[i];
            //        }

            //    }
            //    Console.WriteLine(newCustom);
            //}
            //CustomSubstring();
            #endregion


            //OverLoad_2
            static void CustomSubstring2()
            {
                string custom2 = Console.ReadLine();
                string newCustom2 = "";
                int count = custom2.Length;
                Console.WriteLine($"Enter to index(0-{count - 1})");
                int index1 = int.Parse(Console.ReadLine());
                Console.WriteLine($"Enter to Lenght(0-{count - 1})");
                int length = int.Parse(Console.ReadLine());
                while (true)
                {
                    if (index1 > count || length>count)
                    {
                        Console.WriteLine($"Enter to index(0-{count - 1})");
                        index1 = int.Parse(Console.ReadLine());
                        Console.WriteLine($"Enter to Lenght(0-{count - 1})");
                        length = int.Parse(Console.ReadLine());
                    }
                    break;
                }

                for (int i = 0; i < length; i++)
                {

                    if (i >= index1 && i <= length)
                    {
                        newCustom2 += custom2[i];
                    }

                }
                Console.WriteLine(newCustom2);

            }
            CustomSubstring2();












        }
    }
}
