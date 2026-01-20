using System;
namespace inl6._6
{
    class Program
    {
        static void stora(string text)
        {
            string[] ord = text.Split(' ');
            bool nästa = true;
            for(int i = 0; i < ord.Length; i++)
            {
                if (nästa)
                {
                    Console.Write(ord[i].ToUpper());
                    nästa = false;
                }
                else
                {
                    Console.Write(ord[i].ToLower());
                    nästa = true;
                }
                Console.Write(" ");
            }
            Console.WriteLine();
        }
        static void Main(string[] args)
        {
            stora("Ammen, läser du dethär? om du gör det så säg det nästa programmeringslektion :)");
        }
    }
}