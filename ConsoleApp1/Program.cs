using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Choose question number (1 - 20):");
        int choice = int.Parse(Console.ReadLine());

        switch (choice)
        {
            case 1: Q1(); break;
            case 2: Q2(); break;
            case 3: Q3(); break;
            case 4: Q4(); break;
            case 5: Q5(); break;
            case 6: Q6(); break;
            case 7: Q7(); break;
            case 8: Q8(); break;
            case 9: Q9(); break;
            case 10: Q10(); break;
            case 11: Q11(); break;
            case 12: Q12(); break;
            case 13: Q13(); break;
            case 14: Q14(); break;
            case 15: Q15(); break;
            case 16: Q16(); break;
            case 17: Q17(); break;
            case 18: Q18(); break;
            case 19: Q19(); break;
            case 20: Q20(); break;
            default: Console.WriteLine("Invalid choice"); break;
        }
    }

    // ============ Q1 ============
    static void Q1()
    {
        Console.Write("Enter first number: ");
        int num1 = int.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        int num2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Sum: " + (num1 + num2));
        Console.WriteLine("Difference: " + (num1 - num2));
        Console.WriteLine("Product: " + (num1 * num2));
        if (num2 != 0)
            Console.WriteLine("Quotient: " + (num1 / num2));
        else
            Console.WriteLine("Cannot divide by zero!");
    }

    // ============ Q2 ============
    static void Q2()
    {
        Console.Write("Enter first number: ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Enter second number: ");
        int b = int.Parse(Console.ReadLine());
        Console.WriteLine(a == b ? "Numbers are equal" : "Numbers are not equal");
    }

    // ============ Q3 ============
    static void Q3()
    {
        Console.Write("Enter age: ");
        int age = int.Parse(Console.ReadLine());
        Console.Write("Enter salary: ");
        int salary = int.Parse(Console.ReadLine());
        Console.WriteLine((age > 18 && salary > 5000) ? "Condition true" : "Condition false");
    }

    // ============ Q4 ============
    static void Q4()
    {
        int x = 5, y = 10;
        x = y;
        Console.WriteLine("x = y => " + x);
        x += y;
        Console.WriteLine("x += y => " + x);
    }

    // ============ Q5 ============
    static void Q5()
    {
        int z = 5;
        Console.WriteLine("z++ = " + (z++));
        Console.WriteLine("++z = " + (++z));
        Console.WriteLine("z-- = " + (z--));
        Console.WriteLine("--z = " + (--z));
    }

    // ============ Q6 ============
    static void Q6()
    {
        Console.Write("Enter a number: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine(n % 2 == 0 ? "Even" : "Odd");
    }

    // ============ Q7 ============
    static void Q7()
    {
        string str = null;
        string result = (str != null) ? str : "Default value";
        Console.WriteLine(result);
        if (str == null) str = "Now assigned (manual instead of ??=)";
        Console.WriteLine(str);
    }

    // ============ Q8 ============
    static void Q8()
    {
        string firstName = "Ali";
        string lastName = "Ahmed";
        Console.WriteLine("Concatenation: " + firstName + " " + lastName);
        Console.WriteLine("Interpolation: " + firstName + " " + lastName);
    }

    // ============ Q9 ============
    static void Q9()
    {
        Console.WriteLine(DateTime.Now.ToString("dd/MM/yyyy"));
    }

    // ============ Q10 ============
    static void Q10()
    {
        string s1 = "Hello";
        string s2 = s1.Replace("H", "J");
        Console.WriteLine(s1);
        Console.WriteLine(s2);
        Console.WriteLine(object.ReferenceEquals(s1, s2));
    }

    // ============ Q11 ============
    static void Q11()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("First sentence.");
        sb.AppendLine("Second sentence.");
        sb.AppendLine("Third sentence.");
        Console.WriteLine("Before removal:\n" + sb);
        sb.Replace("Second sentence.\n", "");
        Console.WriteLine("After removal:\n" + sb);
    }

    // ============ Q12 ============
    static void Q12()
    {
        Console.Write("Enter grade: ");
        int grade = int.Parse(Console.ReadLine());
        Console.WriteLine(grade >= 50 ? "Pass" : "Fail");
    }

    // ============ Q13 ============
    static void Q13()
    {
        Console.Write("Enter number (1-3): ");
        int choice = int.Parse(Console.ReadLine());
        switch (choice)
        {
            case 1: Console.WriteLine("One"); break;
            case 2: Console.WriteLine("Two"); break;
            case 3: Console.WriteLine("Three"); break;
            default: Console.WriteLine("Invalid"); break;
        }
    }

    // ============ Q14 ============
    static void Q14()
    {
        Console.Write("Enter number (1-3): ");
        int choice = int.Parse(Console.ReadLine());
        if (choice == 1) Console.WriteLine("One");
        else if (choice == 2) Console.WriteLine("Two");
        else if (choice == 3) Console.WriteLine("Three");
        else Console.WriteLine("Invalid");
    }

    // ============ Q15 ============
    static void Q15()
    {
        for (int i = 1; i <= 10; i++)
            Console.WriteLine(i);
    }

    // ============ Q16 ============
    static void Q16()
    {
        string[] students = { "Ali", "Omar", "Sara", "Nour", "Mona" };
        foreach (var student in students)
            Console.WriteLine(student);
    }

    // ============ Q17 ============
    static void Q17()
    {
        int sum = 0, input;
        while (true)
        {
            Console.Write("Enter number (0 to stop): ");
            input = int.Parse(Console.ReadLine());
            if (input == 0) break;
            sum += input;
        }
        Console.WriteLine("Total sum = " + sum);
    }

    // ============ Q18 ============
    static void Q18()
    {
        string password;
        do
        {
            Console.Write("Enter password: ");
            password = Console.ReadLine();
        }
        while (password != "1234");
        Console.WriteLine("Access Granted");
    }

    // ============ Q19 ============
    static void Q19()
    {
        int[,] matrix = new int[3, 3];
        int counter = 1;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                matrix[i, j] = counter++;
                Console.Write(matrix[i, j] + " ");
            }
            Console.WriteLine();
        }
    }

    // ============ Q20 ============
    static void Q20()
    {
        int[] arr1 = { 1, 2, 3 };
        int[] shallow = arr1;
        int[] deep = (int[])arr1.Clone();
        shallow[0] = 99;
        Console.WriteLine("Original after shallow change: " + arr1[0]);
        deep[0] = 5;
        Console.WriteLine("Original after deep change: " + arr1[0]);
    }
}
