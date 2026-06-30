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
        }       //first test
        static void TestIndexAndLastIndexOf()       //second test
        {
            MyString s1 = new MyString("mohamed");
            Console.WriteLine(s1.IndexOf('m'));
            Console.WriteLine(s1.LastIndexOf('m'));

        }
        static void TestSubString()               //therid test
        {
            MyString s1 = new MyString("mohamed");
            Console.WriteLine(s1.SubString(1, 2));

        }
        static void TestReplace()               //test  4
        {
            MyString s1 = new MyString("mohamed");
            Console.WriteLine(s1.Replace('m', 'o'));
        }

        static void TestSplit()               //test 5 
        {
            MyString s = new MyString("-mohamed ---ali- amr-");

            MyString[] result = s.Split('-');

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }

        static void TestReverse()           //test  6
        {
            MyString s1 = new MyString("mohamed");
            Console.WriteLine(s1.Reverse());
        }
        static void TestTrim()             //test  7
        {
            MyString s1 = new MyString("                              mohamed                       ");
            Console.WriteLine(s1.Trim());
        }

        static void TestOperator()        //test 8
        {
            MyString s1 = new MyString("mohamed");
            MyString s2 = new MyString("yosef");
            var result = s1 + s2;
            Console.WriteLine(result);
        }

        static void TestImplicitConversion()   //test 9
        {
            MyString s1 = new MyString("mohamed");
            s1 = " ";

        }
        static void TestComperasone()        //test 10
        {
            MyString s1 = new MyString("mohamed");
            MyString s2 = new MyString("mohamed");
            MyString s3 = new MyString("yousef");
            Console.WriteLine(s1.Equals(s2));
            Console.WriteLine(s1.Equals(s3));
            int comparItem = s1.Compareto(s2);
            comparItem = s1.Compareto(s3);

        }

        static void TestJoin()              //test 11
        {

            string[] values = { "yousef", "amr" };
            Console.WriteLine(MyString.Join(",", values));
        }

        static void TestStartWith()       //test 12
        {
            MyString s = new MyString("yousef");
            Console.WriteLine(s.StartWith("yo"));
            Console.WriteLine(s.StartWith("g"));
        }
        static void TestEndWith()       //test 13
        {
            MyString s = new MyString("yousef");
            Console.WriteLine(s.EndWith("ef"));
            Console.WriteLine(s.EndWith("g"));
        }

        static void TestContains()       //test 14
        {
            MyString s = new MyString("yousef amr");
            Console.WriteLine(s.Contains("yo"));
            Console.WriteLine(s.Contains("g"));
            Console.WriteLine(s.Contains("amr"));

        }
        static void TestGetWords()       //test 15
        {
            MyString s = new MyString("yousef amr mohamed");
            s.GetWords();


        }
        static void TestInsert()       //test 16
        {
            MyString s = new MyString("yousef amr mohamed");
            Console.WriteLine(s.Insert(5, "&&&&"));


        }

        static void TestRemove()      //test 17
        {
            MyString s = new MyString("yousef amr");
            Console.WriteLine(s.Remove(7, 2));

        }

        static void TestPading()   //test 18
        {
            MyString S = new MyString("22");
            Console.WriteLine(S.PadLeft(5, '0'));
            Console.WriteLine(S.PadRight(5, '0'));
            Console.WriteLine(S.PadRight(5));
            Console.WriteLine(S.PadLeft(5));

        }

        static void TestReplaseSubString()  //test 19
        {
            MyString s = new MyString("yousef amr");
            MyString s2 = s.ReplaceSubString("amr", "yousef");
            Console.WriteLine(s2);
        }

        static void TestSplitByLength()  //test 20
        {
            MyString s = new MyString("tfdvvnfsp0f");
            s.SplitByLength(3);
        }

        static void TestTrucate()  //test 21
        {

            MyString s = new MyString("tfdvvnfsp0f");
            s.Truncate(3, "...");


        }
        static void TestNormalize()  //test 22
        {

            MyString s = new MyString("tfd      vvn          fsp0f");
            Console.WriteLine(s.Normalize());


        }

        static void TestTitleCase()  //test 23
        {
            MyString s = new MyString("tfd      vvn          fsp0f");
            Console.WriteLine(s.ToTitleCase());
        }
        static void TestSubStringBeforAndAfter()  //test 24
        {
            MyString s = new MyString("c## is Cool");
            Console.WriteLine(s.SubStringBefore("#"));
            Console.WriteLine(s.SubStringAfter("##"));
        }
        static void TestSplitLies()  //test 25
        {
            MyString s = new MyString("yousef \n amr\n dev");
            var lines = s.SplitLines();
            foreach (var line in lines)
                Console.WriteLine(line);

        }
        static void TestCountOccurence()  //test 26
        {
            MyString s = new MyString("banana");
            Console.WriteLine(s.CountOccurrence('n'));

        }

        static void Main(string[] args)
        {

            // TestMainBasicStructure();       // first test 
            // TestIndexAndLastIndexOf();      //second test
            // TestSubString();                //therid test
            //  TestReplace();                 //test  4
            // TestSplit();                    //test 5
            // TestReverse();                  //test 6
            //  TestTrim();                    //test 7
            // TestOperator();                  //test 8
            // TestImplicitConversion();           //test 9
            //     TestComperasone();             //test 10
            // TestJoin();                         //test 11
            //TestStartWith();      //test 12
            //TestEndWith();       //test 13
            //  TestContains();       //test 14
            // TestGetWords();     //test 15
            //TestInsert();       //test 16
            // TestRemove();     //test 17
            //TestPading();  //test 18
            // TestReplaseSubString();   //test 19
            // TestSplitByLength();       //test 20
            //TestTrucate(); //test 21
            // TestNormalize(); //test 22
            // TestTitleCase();  //test 23
            // TestSubStringBeforAndAfter();//test 24
            //  TestSplitLies();  //test 25
            TestCountOccurence(); //test 26
        }
    }
}
