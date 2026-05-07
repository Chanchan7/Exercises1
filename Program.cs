using System;
class program
{
    static void Main()
    {
        // ===== Bài 1 =====
        Console.WriteLine("BAI 1: Tinh toan 2 so");
        Console.Write("Nhap so thu nhat: ");
        double num1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Nhap so thu hai: ");
        double num2 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Nhap phep toan (+, -, *, x, /): ");
        char op = Convert.ToChar(Console.ReadLine());

        double result = 0;

        switch (op)
        {
            case '+':
                result = num1 + num2;
                Console.WriteLine("Ket qua: " + result);
                break;

            case '-':
                result = num1 - num2;
                Console.WriteLine("Ket qua: " + result);
                break;

            case '*':
            case 'x':
                result = num1 * num2;
                Console.WriteLine("Ket qua: " + result);
                break;

            case '/':
                if (num2 != 0)
                {
                    result = num1 / num2;
                    Console.WriteLine("Ket qua: " + result);
                }
                else
                {
                    Console.WriteLine("Khong the chia cho 0");
                }
                break;

            default:
                Console.WriteLine("Phep toan khong hop le");
                break;
        }
        Console.WriteLine("\n========================\n");
        // ==== Bài 2 ====
        Console.WriteLine("BAI 2: Gia tri ham x = y^2 + 2y + 1");
        for (int y = -5; y <= 5; y++)
        {
            int x = y * y + 2 * y + 1;
            Console.WriteLine("y = " + y + " => x = " + x);
        }
        Console.WriteLine("\n===================\n);");
        // ===== Bài 3 =====
        Console.WriteLine("BAI 3: Tinh van toc");
        Console.Write("Nhap quang duong (km): ");
        double distance = Convert.ToDouble(Console.ReadLine());
        Console.Write("Nhap gio: ");
        int hours = Convert.ToInt32(Console.ReadLine());
        Console.Write("Nhap phut: ");
        int minutes = Convert.ToInt32(Console.ReadLine());
        Console.Write("Nhap giay: ");
        int seconds = Convert.ToInt32(Console.ReadLine());
        double totalHours = hours + (minutes / 60.0) + (seconds / 3600.0);
        double kmh = distance / totalHours;
        double milesh = kmh * 0.621371;
        Console.WriteLine("Toc do km/h: " + kmh);
        Console.WriteLine("Toc do miles/h: " + milesh);

        Console.WriteLine("\n========================\n");
        // ===== Bài 4 =====
        Console.WriteLine("Bai 4: Dien tich va the tich hinh cau:");
        Console.Write("Nhap ban kinh hinh cau: ");
        double r = Convert.ToDouble(Console.ReadLine());
        double surface = 4 * Math.PI * r * r;
        double volume = (4.0 / 3.0) * Math.PI * r * r * r;
        Console.WriteLine("Dien tich be mat: " + surface);
        Console.WriteLine("The tich: " + volume);
        Console.WriteLine("\n=================\n");
        // ===== Bài 5 =====
        Console.WriteLine("BAI 5: Kiem tra ky tu");

        Console.Write("Nhap 1 ky tu: ");
        char ch = Convert.ToChar(Console.ReadLine());

        if ("aeiouAEIOU".Contains(ch))
        {
            Console.WriteLine("Day la nguyen am");
        }
        else if (char.IsDigit(ch))
        {
            Console.WriteLine("Day la chu so");
        }
        else
        {
            Console.WriteLine("Day la ky tu khac");
        } 
    }
}