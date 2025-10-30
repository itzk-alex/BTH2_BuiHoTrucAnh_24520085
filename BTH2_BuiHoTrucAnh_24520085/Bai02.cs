using System;
using System.IO;
namespace BTH2_BuiHoTrucAnh_24520085
{
    class Bai02
    {
        public static void Run()
        {


            Console.Write("Nhap duong dan thu muc:");
            string path = Console.ReadLine();
            if (!Directory.Exists(path))
            {
                Console.WriteLine("Khong tim thay thu muc.");
                return;
            }


            Console.WriteLine("\n== DANH SACH THU MUC CON ==");
            string[] directories = Directory.GetDirectories(path);
            foreach (string dir in directories)
            {
                DirectoryInfo info = new DirectoryInfo(dir);
                Console.WriteLine($"Time: {info.CreationTime} \t [DIR] {info.Name}");
            }


            Console.WriteLine("\n== DANH SACH TAP TIN ==");
            string[] files = Directory.GetFiles(path);
            foreach (string file in files)
            {
                FileInfo info = new FileInfo(file);
                Console.WriteLine($"Time: {info.CreationTime} \t [FILE] {info.Name}");
            }
        }
    }
}
