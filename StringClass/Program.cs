using System;

namespace StringClass
{
    internal class Program
    {
        static void TestMainBasicStructure()
        {
            MyString s1 = new MyString("test string class");
            Console.WriteLine(s1);
            Console.WriteLine(s1[2]);

            MyString s2 = new MyString('z', 5);
            Console.WriteLine(s2);



        }
        static void Main(string[] args)
        {
            TestMainBasicStructure();
        }
    }
}
