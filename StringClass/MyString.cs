using System;

namespace StringClass
{
    internal class MyString
    {
        private char[] ArrChar;
        public int Length
        {
            get
            {
                int count = 0;

                foreach (char item in ArrChar)
                {
                    count++;
                }

                return count;
            }
        }
        public MyString(string value)
        {
            //if (string.IsNullOrEmpty(value))
            //    ArrChar = Array.Empty<char>();
            //else
            //ArrChar = value.ToCharArray();


            ArrChar = value?.ToCharArray() ?? Array.Empty<char>();  //best form
        }
        public MyString()
        {
            ArrChar = Array.Empty<char>();
        }
        public MyString(char c, int count)
        {
            ArrChar = new char[count];

            for (int i = 0; i < count; i++)
            {
                ArrChar[i] = c;
            }
        }
        public char this[int index]
        {
            get
            {
                if (index < 0 || index >= ArrChar.Length)
                    throw new IndexOutOfRangeException();
                return ArrChar[index];
            }

        }

        public override string ToString()
        {
            string s = string.Empty;
            foreach (var item in ArrChar)
            {
                s += item;
            }
            return s;
        }

    }
}
