using BTH2_BuiHoTrucAnh_24520085;
using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== CHON BAI TAP ===");
            Console.WriteLine("1. Bài 01");
            Console.WriteLine("2. Bài 02");
            Console.WriteLine("3. Bài 03");
            Console.WriteLine("4. Bài 04");
            Console.WriteLine("5. Bài 05");
            Console.WriteLine("0. Thoát");
            Console.Write("Nhap so bai: ");

            string input = Console.ReadLine();
            Console.WriteLine();

            switch (input)
            {
                case "1":
                    Bai01.Run();
                    break;
                case "2":
                    Bai02.Run();
                    break;
                case "3":
                    Bai03.Run();
                    break;
                case "4":
                    PhanSo.Run();
                    break;
                case "5":
                    Bai05.Run();
                    break;
                case "0":
                    Console.WriteLine("Ket thuc chuong trinh.");
                    return;
                default:
                    Console.WriteLine("Lua chon khong hop le. Vui long thu lai.");
                    break;
            }

            Console.WriteLine("\nNhan phim bat ki de tiep tuc...");
            Console.ReadKey();
        }
    }
}