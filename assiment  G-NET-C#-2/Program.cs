using System;

class Program
{
    static void Main()
    {
        #region Q1
        double d = 9.99;
        int x = (int)d;
        Console.WriteLine(x);
        // Output: 9
        // Explanation: Explicit cast من double لـ int بيشيل الجزء العشري بدون تقريب
        #endregion

        #region Q2
        int n = 5;
        double d2 = n / 2.0; // smallest change
        Console.WriteLine(d2);
        // Output: 2.5
        // Explanation: القسمة كانت int/int فالناتج int
        // حولنا واحد منهم double علشان القسمة تبقى floating-point
        #endregion

        #region Q3
        int age = int.Parse(Console.ReadLine());
        // Explanation: بنقرأ input كنص وبنحوله لـ int
        #endregion

        #region Q4
        string s = "12a";
        // int x2 = int.Parse(s); // Runtime Exception
        // Explanation: FormatException لأن النص فيه حرف غير رقمي
        #endregion

        #region Q5
        string s2 = "12a";
        if (int.TryParse(s2, out int result))
            Console.WriteLine(result);
        else
            Console.WriteLine("Invalid");
        // Explanation: TryParse آمنة ومبتعملش Exception
        #endregion

        #region Q6
        object o1 = 10;
        int a = (int)o1;
        Console.WriteLine(a + 1);
        // Output: 11
        // Explanation: Boxing ثم Unboxing ناجح لأن النوع الأصلي int
        #endregion

        #region Q7
        object o2 = 10;
        // long x2 = (long)o2; // InvalidCastException
        long x2 = Convert.ToInt64(o2);
        Console.WriteLine(x2);
        // Explanation: لا ينفع cast مباشر من object يحتوي int إلى long
        // Convert بيحول القيمة مش النوع
        #endregion

        #region Q8
        object o3 = 10;
        long x3 = o3 is long l ? l : Convert.ToInt64(o3);
        Console.WriteLine(x3);
        // Explanation: منع Exception باستخدام pattern matching + Convert
        #endregion

        #region Q9
        string? name = null;
        Console.WriteLine(name?.Length);
        // Output: (empty line)
        // Explanation: ?. يرجع null بدل Exception
        #endregion

        #region Q10
        string? name2 = null;
        int length = name2?.Length ?? 0;
        Console.WriteLine(length);
        // Output: 0
        // Explanation: ?? بيحدد قيمة افتراضية لو النتيجة null
        #endregion

        #region Q11
        // string? s3 = null;
        // int x4 = int.Parse(s3 ?? "0");
        // Console.WriteLine(x4);

        // Problem:
        // لو s = "abc" → Exception
        // Solution:
        int x4;
        if (!int.TryParse(s3, out x4))
            x4 = 0;
        #endregion

        #region Q12
        // string? s4 = null;
        // Console.WriteLine(s4!.Length); // NullReferenceException

        // Explanation:
        // ! بيسكت التحذير بس مش بيمنع الـ Exception
        // Solution:
        Console.WriteLine(s4?.Length ?? 0);
        #endregion

        #region Q13
        // string? s5 = null;
        // int x5 = Convert.ToInt32(s5);
        // Console.WriteLine(x5);

        // Output: 0
        // Explanation: Convert.ToInt32(null) يرجع 0
        #endregion

        #region Q14
        // string? s6 = null;

        // A
        // int a6 = int.Parse(s6); // Exception

        // B
        // int b6 = Convert.ToInt32(s6); // 0

        // Explanation:
        // Parse لا يقبل null
        // Convert يتعامل مع null ويعيد القيمة الافتراضية
        #endregion

        #region Q15
        string? user = null;
        Console.WriteLine((user ?? "Guest").ToUpper());
        // Explanation:
        // لو user = null → Guest
        // غير كده → الاسم Uppercase
        #endregion
    }
}
