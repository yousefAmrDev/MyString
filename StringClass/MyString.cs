using System;
using System.Collections.Generic;
using System.Text;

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

        public MyString[] Split(char delimiter)
        {
            int index = 0;
            int count = 1;
            for (int i = 1; i < ArrChar.Length - 1; i++)
            {
                if (ArrChar[i] == delimiter && ArrChar[i - 1] != delimiter)
                {
                    count++;
                    continue;
                }
            }

            string[] newArr = new string[count];

            for (int i = 0; i < ArrChar.Length; i++)
            {
                if (ArrChar[i] != delimiter)
                    newArr[index] += ArrChar[i];
                else if (ArrChar[i] == delimiter && i != ArrChar.Length && i != 0 && ArrChar[i - 1] != delimiter)
                    index++;
                else
                    continue;
            }

            MyString[] result = new MyString[count];

            for (int i = 0; i < count; i++)
            {
                result[i] = new MyString(newArr[i]);
            }

            return result;

        }

        public MyString Reverse()
        {
            char[] newArr = new char[ArrChar.Length];
            int temp = 0;
            for (int i = ArrChar.Length - 1; i >= 0; i--)
            {
                newArr[i] = ArrChar[temp];
                temp++;
            }
            return new MyString(new string(newArr));
        }

        public MyString Trim()
        {


            int start = 0;

            while (start < ArrChar.Length && ArrChar[start] == ' ')
                start++;

            int end = ArrChar.Length - 1;

            while (end >= start && ArrChar[end] == ' ')
                end--;
            char[] newArr = new char[end - start + 1];

            for (int i = start; i <= end; i++)
            {
                newArr[i - start] = ArrChar[i];
            }
            return new MyString(new string(newArr));

        }

        public static MyString operator +(MyString s1, MyString s2)
        {
            string result = s1.ToString() + s2.ToString();
            return new MyString(result);

        }
        public static implicit operator MyString(string value)
        {
            return new MyString(value);

        }

        public override bool Equals(object? obj)
        {
            if (obj == null)
                return false;

            if (obj is not MyString other)
                return false;

            if (other.Length != this.Length)
                return false;


            for (int i = 0; i < this.Length; i++)
            {
                if (this[i] != other[i])
                    return false;
            }
            return true;
        }

        public int Compareto(MyString other)
        {
            int length = Math.Min(this.Length, other.Length);
            for (int i = 0; i < length; i++)
            {
                if (this[i] < other[i])
                    return -1;
                else if (this[i] > other[i])
                    return 1;

            }
            if (this.Length < other.Length)
                return -1;
            else if (this.Length > other.Length)
                return 1;
            else
                return 0;
        }

        public static MyString Join(string separator, string[] values)
        {
            if (values == null || values.Length == 0)
                return new MyString("");
            MyString s = values[0];

            for (int i = 1; i < values.Length; i++)
            {
                s += separator + (MyString)values[i];
            }
            return s;
        }

        public bool StartWith(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length > Length)
                return false;
            for (int i = 0; i < value.Length; i++)
            {
                if (value[i] != this[i])
                    return false;
            }
            return true;
        }
        public bool EndWith(string value)
        {
            if (string.IsNullOrEmpty(value) || value.Length > Length)
                return false;
            int start = this.Length - value.Length;
            for (int i = start; i < this.Length; i++)
            {
                if (value[i - start] != this[i])
                    return false;
            }
            return true;
        }
        int SearchFor(string value)
        {

            if (string.IsNullOrEmpty(value) || value.Length > Length)
                return -1;

            for (int i = 0; i <= Length - value.Length; i++)
            {
                bool match = true;

                for (int j = 0; j < value.Length; j++)
                {

                    if (this[i + j] != value[j])
                    {
                        match = false;
                        break;
                    }
                }


                if (match)
                    return i;
            }


            return -1;
        }
        public bool Contains(string value)
        {
            bool found = SearchFor(value) > -1 ? true : false;
            return found;
        }

        public MyString[] GetWords()
        {
            List<MyString> lst = new List<MyString>();
            {
                //string ward = string.Empty;
                //for (int i = 0; i < Length; i++)
                //{
                //    if (this[i] != ' ')
                //        ward += this[i];
                //    else if (this[i] == ' ' && ward.Length > 0)
                //    {
                //        lst.Add(ward);
                //        ward = string.Empty;
                //    }

                //}
                //if (ward.Length > 0)
                //    lst.Add(ward);
                //return lst.ToArray();
            } // not efficient

            StringBuilder ward = new StringBuilder();
            for (int i = 0; i < Length; i++)
            {
                if (this[i] != ' ')
                    ward.Append(this[i]);
                else if (this[i] == ' ' && ward.Length > 0)
                {
                    lst.Add(ward.ToString());
                    ward.Clear();
                }

            }
            if (ward.Length > 0)
                lst.Add(ward.ToString());
            return lst.ToArray();
        }

        public MyString Insert(int index, string value)
        {
            if (index < 0 || index > Length || value == null)
                throw new ArgumentException();

            char[] newArr = new char[Length + value.Length];


            for (int i = 0; i < index; i++)
            {
                newArr[i] = this[i];
            }


            for (int i = index; i < index + value.Length; i++)
            {
                newArr[i] = value[i - index];
            }


            for (int i = index + value.Length; i < newArr.Length; i++)
            {
                newArr[i] = this[i - value.Length];
            }

            return new MyString(new string(newArr));
        }

        public MyString Remove(int index, int length)
        {
            if (index < 0 || length < 0 || index + length > Length)
                throw new ArgumentException();

            char[] newArr = new char[Length - length];

            for (int i = 0; i < index; i++)
            {
                newArr[i] = this[i];
            }
            for (int i = index; i < newArr.Length; i++)
            {
                newArr[i] = this[i + length];
            }
            return new MyString(new string(newArr));
        }

        public MyString PadLeft(int totalWidth, char paddingChar)
        {
            if (totalWidth <= Length)
                return this;

            int paddingCount = totalWidth - Length;

            char[] newArr = new char[totalWidth];

            for (int i = 0; i < paddingCount; i++)
            {
                newArr[i] = paddingChar;
            }

            for (int i = paddingCount; i < totalWidth; i++)
            {
                newArr[i] = this[i - paddingCount];
            }

            return new MyString(new string(newArr));
        }
        public MyString PadRight(int totalWidth, char paddingChar)
        {
            if (totalWidth <= Length)
                return this;

            int paddingCount = totalWidth - Length;

            char[] newArr = new char[totalWidth];

            for (int i = 0; i < Length; i++)
            {
                newArr[i] = this[i];
            }

            for (int i = Length; i < totalWidth; i++)
            {
                newArr[i] = paddingChar;
            }

            return new MyString(new string(newArr));
        }
        public MyString PadLeft(int totalWidth)
        {
            return PadLeft(totalWidth, ' ');
        }

        public MyString PadRight(int totalWidth)
        {
            return PadRight(totalWidth, ' ');
        }

        public MyString ReplaceSubString(string oldSubString, string newSubString)
        {
            if (string.IsNullOrEmpty(oldSubString))
                return this;

            int index = SearchFor(oldSubString);

            if (index == -1)
                return this;

            MyString afterRemove = Remove(index, oldSubString.Length);

            return afterRemove.Insert(index, newSubString);
        }

        public MyString SplitByLength(int length)
        {

            int newLength = (Length % length == 0) ? Length / length : (Length / length) + 1;
            string[] splitArr = new string[newLength];
            int index = 0;
            for (int i = 0; i < Length; i++)
            {
                splitArr[index] += this[i];
                if ((i + 1) % length == 0)
                    index++;

            }
            return splitArr.ToString();
        }

        public MyString Truncate(int length, string ellipsis)
        {
            if (length < 0)
                throw new ArgumentException();

            if (length >= Length)
                return this;

            MyString newString = this.SubString(0, length);

            return newString + ellipsis;
        }

        public MyString Normalize()
        {
            List<char> temp = new List<char>();
            if (Length == 0)
                return this;

            for (int i = 0; i < Length - 1; i++)
            {
                if (this[i] == ' ' && this[i + 1] == ' ')
                    continue;

                temp.Add(this[i]);
            }
            if (this[Length - 1] != ' ')
                temp.Add(this[Length - 1]);

            return new MyString(new string(temp.ToArray())).Trim();
        }

        public MyString ToTitleCase()
        {
            MyString titleString = this.Normalize();
            char[] chars = titleString.ToString().ToCharArray();
            if (titleString.Length > 0 && char.IsLetter(titleString[0]))
            {
                chars[0] = char.ToUpper(chars[0]);
            }
            for (int i = 0; i < titleString.Length; i++)
            {
                if (titleString[i] == ' ')
                {
                    if (char.IsLetter(titleString[i + 1]) && char.IsLower(titleString[i + 1]))
                    {
                        chars[i + 1] = char.ToUpper(chars[i + 1]);
                    }
                }
            }
            return new MyString(new string(chars));
        }
        public MyString SubStringBefore(string delimiter)
        {
            int index = SearchFor(delimiter);
            return (index < 0) ? new MyString("") : this.SubString(0, index);

        }
        public MyString SubStringAfter(string delimiter)
        {
            int index = SearchFor(delimiter);
            return (index < 0) ? new MyString("") : this.SubString(index + delimiter.Length, Length - index - delimiter.Length);

        }
        public MyString[] SplitLines()
        {
            List<MyString> lst = new List<MyString>();

            StringBuilder word = new StringBuilder();

            for (int i = 0; i < Length; i++)
            {
                if (this[i] != '\n')
                {
                    word.Append(this[i]);
                }
                else
                {
                    lst.Add(word.ToString());
                    word.Clear();
                }
            }

            if (word.Length > 0)
                lst.Add(word.ToString());

            return lst.ToArray();
        }

        public int CountOccurrence(char c)
        {
            int count = 0;
            for (int i = 0; i < Length; i++)
            {
                if (this[i] == c)
                    count++;
            }
            return count;
        }
        #endregion

    }
}
