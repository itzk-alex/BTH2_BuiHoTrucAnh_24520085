using System;
using System.Collections.Generic;

namespace BTH2_BuiHoTrucAnh_24520085
{
    class Bai03
    {
        static void NhapMaTran(int[,] a, int n, int m)
        {
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"a[{i},{j}] = ");
                    a[i, j] = int.Parse(Console.ReadLine());
                }
        }

        static void XuatMaTran(int[,] a, int n, int m)
        {
            Console.WriteLine("\nMa tran:");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                    Console.Write(a[i, j] + "\t");
                Console.WriteLine();
            }
        }

        static (int, int) TimPhanTuTrongMaTran(int[,] a, int n, int m, int x)
        {
            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (a[i, j] == x)
                        return (i, j);
            return (-1, -1);
        }

        static bool IsPrime(int n)
        {
            if (n < 2) return false;
            for (int i = 2; i <= Math.Sqrt(n); i++)
                if (n % i == 0) return false;
            return true;
        }

        static void XuatMangSoNguyenTo(int[,] a, int n, int m)
        {
            Console.WriteLine("\nCac so nguyen to trong ma tran:");
            HashSet<int> primes = new HashSet<int>();

            for (int i = 0; i < n; i++)
                for (int j = 0; j < m; j++)
                    if (IsPrime(a[i, j]))
                        primes.Add(a[i, j]);

            foreach (var p in primes)
                Console.Write(p + "\t");
            Console.WriteLine();
        }

        static void DongCoNhieuSoNguyenToNhat(int[,] a, int n, int m)
        {
            int dongMax = -1, maxCount = 0;

            for (int i = 0; i < n; i++)
            {
                int count = 0;
                for (int j = 0; j < m; j++)
                    if (IsPrime(a[i, j])) count++;

                if (count > maxCount)
                {
                    maxCount = count;
                    dongMax = i;
                }
            }

            if (dongMax == -1)
            {
                Console.WriteLine("Khong co dong nao chua so nguyen to.");
                return;
            }

            Console.WriteLine($"\nDong co nhieu so nguyen to nhat la dong {dongMax + 1} voi {maxCount} so nguyen to.");
        }

        public static void Run()
        {
            Console.Write("Nhap so dong: ");
            int n = int.Parse(Console.ReadLine());

            Console.Write("Nhap so cot: ");
            int m = int.Parse(Console.ReadLine());

            if (n <= 0 || m <= 0)
            {
                Console.WriteLine("Khong tao duoc ma tran! Hay nhap lai so nguyen duong.");
                return;
            }

            int[,] arr = new int[n, m];

            NhapMaTran(arr, n, m);
            XuatMaTran(arr, n, m);

            Console.Write("\nNhap phan tu can tim: ");
            int x = int.Parse(Console.ReadLine());

            (int, int) kq = TimPhanTuTrongMaTran(arr, n, m, x);
            if (kq.Item1 != -1)
                Console.WriteLine($"Phan tu {x} nam o vi tri: ({kq.Item1}, {kq.Item2})");
            else
                Console.WriteLine($"Khong tim thay phan tu {x} trong ma tran.");

            XuatMangSoNguyenTo(arr, n, m);
            DongCoNhieuSoNguyenToNhat(arr, n, m);
        }
    }
}