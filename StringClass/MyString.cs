using System;
using System.Collections.Generic;
using System.Text;

namespace StringClass
{
    internal class MyString
    {
        #region fieldes       //before optimization
        //private char[] ArrChar;
        //public int Length
        //{
        //    get
        //    {
        //        int count = 0;

        //        foreach (char item in ArrChar)
        //        {
        //            count++;
        //        }

        //        return count;
        //    }
        //}
        #endregion

        #region Fields & Properties         //optimized
        private char[] ArrChar;

        public int Length
        {
            get
            {
                // استخدام طول المصفوفة الداخلي مباشرة (أسرع وأكثر أماناً)
                return ArrChar.Length;
            }
        }
        #endregion


        #region Constructors        //before optimization
        //public MyString(string value)
        //{
        //    //if (string.IsNullOrEmpty(value))
        //    //    ArrChar = Array.Empty<char>();
        //    //else
        //    //ArrChar = value.ToCharArray();


        //    ArrChar = value?.ToCharArray() ?? Array.Empty<char>();  //best form
        //}
        //public MyString()
        //{
        //    ArrChar = Array.Empty<char>();
        //}
        //public MyString(char c, int count)
        //{
        //    ArrChar = new char[count];

        //    for (int i = 0; i < count; i++)
        //    {
        //        ArrChar[i] = c;
        //    }
        //}

        #endregion

        #region Constructors        //optimized

        // 1. يقبل نص (String)
        public MyString(string value)
        {
            ArrChar = value?.ToCharArray() ?? Array.Empty<char>();
        }

        // 2. فارغ (Empty)
        public MyString()
        {
            ArrChar = Array.Empty<char>();
        }

        // 3. يقبل حرف مكرر (Char, Count)
        public MyString(char c, int count)
        {
            if (count < 0) throw new ArgumentOutOfRangeException(nameof(count)); // حماية إضافية لو تم إدخال رقم سالب

            ArrChar = new char[count];
            for (int i = 0; i < count; i++)
            {
                ArrChar[i] = c;
            }
        }

        // 4. [إضافة جديدة للتحسين] يقبل مصفوفة حروف مباشرة
        // سيفيدنا جداً في تسريع الدوال القادمة وتوفير الذاكرة
        public MyString(char[] value)
        {
            ArrChar = value ?? Array.Empty<char>();
        }

        #endregion       



        #region Methodes

        public char this[int index]   //After reviewing the code, I noticed that the method is already in its optimal state.
        {
            get
            {
                if (index < 0 || index >= ArrChar.Length)
                    throw new IndexOutOfRangeException();
                return ArrChar[index];
            }

        }

        //public override string ToString()  //before optimization O(n)^2
        //{
        //    string s = string.Empty;
        //    foreach (var item in ArrChar)
        //    {
        //        s += item;
        //    }
        //    return s;
        //}

        public override string ToString()  // Optimized: Using the built-in string constructor allocates memory only once O(N),
                                           // avoiding the high memory overhead and performance cost of string concatenation (+=) in a loop.
        {
            return new string(ArrChar);
        }

        public int IndexOf(char c)    //optimized
        {
            // تعريف المتغير i داخل اللوب أفضل لتنظيم الذاكرة (Scope limitation)
            for (int i = 0; i < ArrChar.Length; i++)
            {
                if (ArrChar[i] == c)
                    return i; // إرجاع المؤشر فور العثور على الحرف
            }
            return -1; // في حال عدم العثور على الحرف
        }

        public int LastIndexOf(char c)      //optimized
        {
            // نبدأ البحث من آخر عنصر في المصفوفة ونتجه تنازلياً
            for (int i = ArrChar.Length - 1; i >= 0; i--)
            {
                if (ArrChar[i] == c)
                    return i;
            }
            return -1;
        }

        //public MyString SubString(int start, int length)   //before optimization
        //{
        //    if (start < 0 || length < 0 || start + length > ArrChar.Length)
        //        throw new ArgumentOutOfRangeException();

        //    char[] newArr = new char[length];
        //    for (int i = 0; i < length; i++)
        //    {
        //        newArr[i] = ArrChar[i + start];
        //    }

        //    return new MyString(new string(newArr));

        //}
        public MyString SubString(int start, int length)   //optimized
        {
            if (start < 0 || length < 0 || start + length > ArrChar.Length)
                throw new ArgumentOutOfRangeException();

            char[] newArr = new char[length];

            // Optimized: Using built-in Array.Copy is faster for memory block transfers than a manual for-loop.
            Array.Copy(ArrChar, start, newArr, 0, length);

            // Optimized: Using our new char[] constructor avoids unnecessary string allocations.
            return new MyString(newArr);
        }

        //public MyString Replace(char replaceFrome, char replaceTo)   //before optimization
        //{


        //    char[] newArr = new char[ArrChar.Length];
        //    for (int i = 0; i < newArr.Length; i++)
        //    {
        //        if (ArrChar[i] == replaceFrome)
        //        {
        //            newArr[i] = replaceTo;
        //        }
        //        else
        //        {
        //            newArr[i] = ArrChar[i];
        //        }
        //    }

        //    return new MyString(new string(newArr));

        //}

        public MyString Replace(char replaceFrom, char replaceTo)
        {
            char[] newArr = new char[ArrChar.Length];
            for (int i = 0; i < newArr.Length; i++)
            {
                newArr[i] = (ArrChar[i] == replaceFrom) ? replaceTo : ArrChar[i];
            }

            // Optimized: Direct array passing
            return new MyString(newArr);
        }

        //public MyString[] Split(char delimiter)   //before optimization
        //{
        //    int index = 0;
        //    int count = 1;
        //    for (int i = 1; i < ArrChar.Length - 1; i++)
        //    {
        //        if (ArrChar[i] == delimiter && ArrChar[i - 1] != delimiter)
        //        {
        //            count++;
        //            continue;
        //        }
        //    }

        //    string[] newArr = new string[count];

        //    for (int i = 0; i < ArrChar.Length; i++)
        //    {
        //        if (ArrChar[i] != delimiter)
        //            newArr[index] += ArrChar[i];
        //        else if (ArrChar[i] == delimiter && i != ArrChar.Length && i != 0 && ArrChar[i - 1] != delimiter)
        //            index++;
        //        else
        //            continue;
        //    }

        //    MyString[] result = new MyString[count];

        //    for (int i = 0; i < count; i++)
        //    {
        //        result[i] = new MyString(newArr[i]);
        //    }

        //    return result;

        //}

        public MyString[] Split(char delimiter)  //optimized
        {
            // نستخدم List لأننا لا نعرف عدد الكلمات المقطعة مسبقاً (ديناميكية الحجم)
            List<MyString> result = new List<MyString>();

            int startIndex = 0; // مؤشر يحدد بداية الكلمة

            for (int i = 0; i < ArrChar.Length; i++)
            {
                if (ArrChar[i] == delimiter)
                {
                    // حساب طول الكلمة المقطوعة
                    int length = i - startIndex;

                    // استقطاع الكلمة باستخدام دالتنا السابقة وإضافتها للقائمة
                    result.Add(this.SubString(startIndex, length));

                    // تحديث البداية لتكون ما بعد الفاصل
                    startIndex = i + 1;
                }
            }

            // إضافة الكلمة الأخيرة المتبقية بعد آخر فاصل
            if (startIndex <= ArrChar.Length)
            {
                result.Add(this.SubString(startIndex, ArrChar.Length - startIndex));
            }

            // Optimized: Clean logic reusing SubString, no memory-heavy += operations.
            return result.ToArray();
        }

        //public MyString Reverse()     //before optimization
        //{
        //    char[] newArr = new char[ArrChar.Length];
        //    int temp = 0;
        //    for (int i = ArrChar.Length - 1; i >= 0; i--)
        //    {
        //        newArr[i] = ArrChar[temp];
        //        temp++;
        //    }
        //    return new MyString(new string(newArr));
        //}

        public MyString Reverse()       //optimized
        {
            char[] newArr = new char[ArrChar.Length];

            for (int i = 0; i < ArrChar.Length; i++)
            {
                newArr[i] = ArrChar[ArrChar.Length - 1 - i];
            }

            return new MyString(newArr);
        }


        //public MyString Trim()     before Optimized
        //{


        //    int start = 0;

        //    while (start < ArrChar.Length && ArrChar[start] == ' ')
        //        start++;

        //    int end = ArrChar.Length - 1;

        //    while (end >= start && ArrChar[end] == ' ')
        //        end--;
        //    char[] newArr = new char[end - start + 1];

        //    for (int i = start; i <= end; i++)
        //    {
        //        newArr[i - start] = ArrChar[i];
        //    }
        //    return new MyString(new string(newArr));

        //}

        public MyString Trim()         //Optimized
        {
            int start = 0;
            while (start < ArrChar.Length && ArrChar[start] == ' ')
                start++;

            int end = ArrChar.Length - 1;
            while (end >= start && ArrChar[end] == ' ')
                end--;

            int newLength = end - start + 1;


            return this.SubString(start, newLength);
        }


        //public static MyString operator +(MyString s1, MyString s2) //before optimization
        //{
        //    string result = s1.ToString() + s2.ToString();
        //    return new MyString(result);

        //}


        public static MyString operator +(MyString s1, MyString s2) //optimized
        {

            char[] newArr = new char[s1.Length + s2.Length];

            Array.Copy(s1.ArrChar, 0, newArr, 0, s1.Length);

            Array.Copy(s2.ArrChar, 0, newArr, s1.Length, s2.Length);

            return new MyString(newArr);
        }

        public static implicit operator MyString(string value)  //optimized
        {
            return new MyString(value);
        }

        public override bool Equals(object? obj)     //optimized
        {

            if (obj is not MyString other)
                return false;


            if (ReferenceEquals(this, other))
                return true;


            if (other.Length != this.Length)
                return false;

            for (int i = 0; i < this.Length; i++)
            {

                if (this.ArrChar[i] != other.ArrChar[i])
                    return false;
            }
            return true;
        }

        public int CompareTo(MyString other)         //optimized
        {

            if (other == null)
                return 1;


            int length = Math.Min(this.Length, other.Length);

            for (int i = 0; i < length; i++)
            {

                if (this.ArrChar[i] < other.ArrChar[i])
                    return -1;
                else if (this.ArrChar[i] > other.ArrChar[i])
                    return 1;
            }

            return this.Length.CompareTo(other.Length);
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
