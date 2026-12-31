using System;

class Program
{
    static void Main(string[] args)
    {
        // חלק א: פעולות void בלי פרמטרים
        PrintHello();
        PrintLine();
        PrintSquare();

        // חלק ב: פעולות void שמקבלות פרמטרים
        PrintGreeting("דנה");
        PrintStars(5);
        PrintRectangle(3, 6);
        PrintSum(4, 7);

        // חלק ג: פעולות שמחזירות ערך
        int number = GetLuckyNumber();
        Console.WriteLine("המספר שלי: " + number);

        int square = Square(6);
        Console.WriteLine("6 בריבוע: " + square);

        int max = Max(12, 9);
        Console.WriteLine("הגדול מבין 12 ו-9: " + max);

        bool even = IsEven(10);
        Console.WriteLine("האם 10 זוגי? " + even);

        double average = Average(90, 85, 77);
        Console.WriteLine("הממוצע: " + average);
    }

    // 1. מדפיסה ברכה
    static void PrintHello()
    {
        Console.WriteLine("שלום לכולם");
    }

    // 2. מדפיסה קו מפריד
    static void PrintLine()
    {
        Console.WriteLine("--------------------");
    }

    // 3. מדפיסה ריבוע קבוע של 3 על 3
    static void PrintSquare()
    {
        Console.WriteLine("***");
        Console.WriteLine("***");
        Console.WriteLine("***");
    }

    // 4. מקבלת שם ומדפיסה ברכה אישית
    static void PrintGreeting(string name)
    {
        Console.WriteLine("שלום " + name);
    }

    // 5. מקבלת מספר ומדפיסה כוכביות בשורה
    static void PrintStars(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Console.Write("*");
        }
        Console.WriteLine();
    }

    // 6. מקבלת גובה ורוחב ומדפיסה מלבן (משתמשת בפעולה 5)
    static void PrintRectangle(int height, int width)
    {
        for (int row = 0; row < height; row++)
        {
            PrintStars(width);
        }
    }

    // 7. מקבלת שני מספרים ומדפיסה את סכומם
    static void PrintSum(int a, int b)
    {
        Console.WriteLine("הסכום: " + (a + b));
    }

    // 8. לא מקבלת כלום ומחזירה מספר
    static int GetLuckyNumber()
    {
        return 7;
    }

    // 9. מחזירה את ריבוע המספר
    static int Square(int x)
    {
        return x * x;
    }

    // 10. מחזירה את הגדול מבין שני מספרים
    static int Max(int a, int b)
    {
        if (a > b)
        {
            return a;
        }
        return b;
    }

    // 11. מחזירה אמת אם המספר זוגי
    static bool IsEven(int num)
    {
        return num % 2 == 0;
    }

    // 12. מחזירה ממוצע של שלושה ציונים
    static double Average(int a, int b, int c)
    {
        return (a + b + c) / 3.0;
    }
}
