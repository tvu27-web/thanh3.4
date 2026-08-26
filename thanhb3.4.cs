using System;

class Program
{
    // =========================
    // BAI TAP 1: CALCULATOR
    // =========================
    static void Calculator()
    {
        Console.Clear();
        Console.WriteLine("===== BAI TAP 1: CALCULATOR =====");

        Console.Write("Nhap so thu nhat a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap so thu hai b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap phep toan (+, -, *, /, %): ");
        char op = char.Parse(Console.ReadLine());

        try
        {
            double result = op switch
            {
                '+' => a + b,
                '-' => a - b,
                '*' => a * b,
                '/' when b != 0 => a / b,
                '%' when b != 0 => a % b,
                '/' or '%' => throw new DivideByZeroException(),
                _ => throw new Exception("Phep toan khong hop le!")
            };

            Console.WriteLine($"Ket qua: {result:F2}");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Loi: Khong the chia cho 0!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Loi: {ex.Message}");
        }
    }

    // =========================
    // BAI TAP 2: PHUONG TRINH BAC 2
    // =========================
    static void QuadraticEquation()
    {
        Console.Clear();
        Console.WriteLine("===== BAI TAP 2: PHUONG TRINH BAC 2 =====");

        Console.Write("Nhap a: ");
        double a = double.Parse(Console.ReadLine());

        Console.Write("Nhap b: ");
        double b = double.Parse(Console.ReadLine());

        Console.Write("Nhap c: ");
        double c = double.Parse(Console.ReadLine());

        if (a == 0)
        {
            if (b == 0)
            {
                if (c == 0)
                {
                    Console.WriteLine("Phuong trinh co vo so nghiem.");
                }
                else
                {
                    Console.WriteLine("Phuong trinh vo nghiem.");
                }
            }
            else
            {
                double x = -c / b;
                Console.WriteLine($"Phuong trinh co nghiem x = {x:F2}");
            }
        }
        else
        {
            double delta = b * b - 4 * a * c;

            if (delta > 0)
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                Console.WriteLine("Phuong trinh co 2 nghiem:");
                Console.WriteLine($"x1 = {x1:F2}");
                Console.WriteLine($"x2 = {x2:F2}");
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);

                Console.WriteLine($"Phuong trinh co nghiem kep x = {x:F2}");
            }
            else
            {
                Console.WriteLine("Phuong trinh vo nghiem.");
            }
        }
    }

    // =========================
    // HAM KIEM TRA SO NGUYEN TO
    // =========================
    static bool IsPrime(int n)
    {
        if (n < 2)
        {
            return false;
        }

        for (int i = 2; i <= Math.Sqrt(n); i++)
        {
            if (n % i == 0)
            {
                return false;
            }
        }

        return true;
    }

    // =========================
    // HAM KIEM TRA SO HOAN HAO
    // =========================
    static bool IsPerfectNumber(int n)
    {
        if (n <= 1)
        {
            return false;
        }

        int sum = 0;

        for (int i = 1; i < n; i++)
        {
            if (n % i == 0)
            {
                sum += i;
            }
        }

        return sum == n;
    }

    // =========================
    // IN DAY FIBONACCI
    // =========================
    static void PrintFibonacci(int n)
    {
        int a = 0;
        int b = 1;

        Console.Write($"Day Fibonacci {n} so: ");

        for (int i = 0; i < n; i++)
        {
            Console.Write(a);

            if (i < n - 1)
            {
                Console.Write(", ");
            }

            int c = a + b;
            a = b;
            b = c;
        }

        Console.WriteLine();
    }

    // =========================
    // BAI TAP 3
    // =========================
    static void PrimeAndFibonacci()
    {
        Console.Clear();
        Console.WriteLine("===== BAI TAP 3: SO NGUYEN TO & FIBONACCI =====");

        Console.Write("Nhap N: ");
        int n = int.Parse(Console.ReadLine());

        if (IsPrime(n))
        {
            Console.WriteLine($"{n} la So nguyen to!");
        }
        else
        {
            Console.WriteLine($"{n} KHONG la So nguyen to.");
        }

        if (IsPerfectNumber(n))
        {
            Console.WriteLine($"{n} la So hoan hao!");
        }
        else
        {
            Console.WriteLine($"{n} KHONG la So hoan hao.");
        }

        PrintFibonacci(n);
    }

    // =========================
    // MAIN - MENU
    // =========================
    static void Main()
    {
        int choice;

        do
        {
            Console.Clear();

            Console.WriteLine("====================================");
            Console.WriteLine("       MENU BAI TAP LAP TRINH.NET");
            Console.WriteLine("====================================");
            Console.WriteLine("1. Chay Bai tap 1 (Calculator)");
            Console.WriteLine("2. Chay Bai tap 2 (Phuong trinh bac 2)");
            Console.WriteLine("3. Chay Bai tap 3 (So nguyen to & Fibonacci)");
            Console.WriteLine("0. Thoat chuong trinh");
            Console.WriteLine("====================================");

            Console.Write("Nhap lua chon: ");
            choice = int.Parse(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    Calculator();
                    Console.WriteLine("\nNhan phim bat ky de quay lai Menu...");
                    Console.ReadKey();
                    break;

                case 2:
                    QuadraticEquation();
                    Console.WriteLine("\nNhan phim bat ky de quay lai Menu...");
                    Console.ReadKey();
                    break;

                case 3:
                    PrimeAndFibonacci();
                    Console.WriteLine("\nNhan phim bat ky de quay lai Menu...");
                    Console.ReadKey();
                    break;

                case 0:
                    Console.Clear();
                    Console.WriteLine("Cam on ban da su dung chuong trinh!");
                    break;

                default:
                    Console.WriteLine("Lua chon khong hop le!");
                    Console.WriteLine("Nhan phim bat ky de thu lai...");
                    Console.ReadKey();
                    break;
            }

        } while (choice != 0);
    }
}
