using System;

namespace StringClass
{
    internal class MyString
    {
        #region fieldes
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
        #endregion
        #region Constructors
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

        #endregion
        #region Methodes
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

        public int IndexOf(char c)
        {
            int i = 0;
            for (i = 0; i < ArrChar.Length; i++)
            {
                if (ArrChar[i] == c)
                    return i;
            }
            return -1;
        }
        public int LastIndexOf(char c)
        {
            int i;
            for (i = ArrChar.Length - 1; i >= 0; i--)
            {
                if (ArrChar[i] == c)
                    return i;
            }
            return -1;
        }
        public MyString SubString(int start, int length)
        {
            if (start < 0 || length < 0 || start + length > ArrChar.Length)
                throw new ArgumentOutOfRangeException();

            char[] newArr = new char[length];
            for (int i = 0; i < length; i++)
            {
                newArr[i] = ArrChar[i + start];
            }

            return new MyString(new string(newArr));

        }
        public MyString Replace(char replaceFrome, char replaceTo)
        {


            char[] newArr = new char[ArrChar.Length];
            for (int i = 0; i < newArr.Length; i++)
            {
                if (ArrChar[i] == replaceFrome)
                {
                    newArr[i] = replaceTo;
                }
                else
                {
                    newArr[i] = ArrChar[i];
                }
            }

            return new MyString(new string(newArr));

        }
        #endregion

    }
}
