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
        }//first test
        static void TestIndexAndLastIndexOf()
        {
            MyString s1 = new MyString("mohamed");
            Console.WriteLine(s1.IndexOf('m'));
            Console.WriteLine(s1.LastIndexOf('m'));

        }
        static void Main(string[] args)
        {

            //TestMainBasicStructure();  // first test 
            TestIndexAndLastIndexOf();

        }
    }
}
