using System;
using System.Collections.Generic;

namespace BTH2_BuiHoTrucAnh_24520085
    {
        class PhanSo : IComparable<PhanSo>
        {
            public int MauSo { get; set; }
            public int TuSo { get; set; }

            public PhanSo(int t = 0, int m = 1)
            {
                TuSo = t;
                MauSo = m;
                if (MauSo == 0) throw new ArgumentException("Mau so khong duoc bang 0");
                RutGon();
            }

            private int UCLN(int a, int b)
            {
                while (b != 0)
                {
                    int r = a % b;
                    a = b;
                    b = r;
                }
                return a;
            }

            private void RutGon()
            {
                int ucln = UCLN(Math.Abs(TuSo), Math.Abs(MauSo));
                TuSo /= ucln;
                MauSo /= ucln;
                if (MauSo < 0)
                {
                    TuSo = -TuSo;
                    MauSo = -MauSo;
                }
            }

            public double GiaTri => (double)TuSo / MauSo;

            public int CompareTo(PhanSo other)
            {
                return GiaTri.CompareTo(other.GiaTri);
            }

            public override string ToString()
            {
                if (MauSo == 1) return $"{TuSo}";
                return $"{TuSo}/{MauSo}";
            }

            public static PhanSo operator +(PhanSo a, PhanSo b)
            {
                return new PhanSo(a.TuSo * b.MauSo + b.TuSo * a.MauSo, a.MauSo * b.MauSo);
            }

            public static PhanSo operator -(PhanSo a, PhanSo b)
            {
                return new PhanSo(a.TuSo * b.MauSo - b.TuSo * a.MauSo, a.MauSo * b.MauSo);
            }

            public static PhanSo operator *(PhanSo a, PhanSo b)
            {
                return new PhanSo(a.TuSo * b.TuSo, a.MauSo * b.MauSo);
            }

            public static PhanSo operator /(PhanSo a, PhanSo b)
            {
                if (b.TuSo == 0) throw new DivideByZeroException("Khong the chia cho phan so 0");
                return new PhanSo(a.TuSo * b.MauSo, b.TuSo * a.MauSo);
            }

            public static void Run()
            {
                static PhanSo NhapPhanSo()
                {
                    while (true)
                    {
                        try
                        {
                            Console.Write("Tu so: ");
                            int tu = int.Parse(Console.ReadLine());
                            Console.Write("Mau so: ");
                            int mau = int.Parse(Console.ReadLine());
                            return new PhanSo(tu, mau);
                        }
                        catch (ArgumentException ex)
                        {
                            Console.WriteLine("Loi: " + ex.Message);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine("Loi khong xac dinh: " + ex.Message);
                        }
                    }
                }       

                Console.WriteLine("Nhap phan so thu nhat:");
                PhanSo ps1 = NhapPhanSo();

                Console.WriteLine("Nhap phan so thu hai:");
                PhanSo ps2 = NhapPhanSo();

                Console.WriteLine($"\nTong: {ps1 + ps2}");
                Console.WriteLine($"Hieu: {ps1 - ps2}");
                Console.WriteLine($"Tich: {ps1 * ps2}");
                Console.WriteLine($"Thuong: {ps1 / ps2}");

                Console.Write("\nNhap so luong phan so: ");
                int n = int.Parse(Console.ReadLine());
                List<PhanSo> dsPhanSo = new List<PhanSo>();

                for (int i = 0; i < n; i++)
                {
                    Console.WriteLine($"\nNhap phan so thu {i + 1}:");
                    dsPhanSo.Add(NhapPhanSo());
                }

                PhanSo max = dsPhanSo[0];
                foreach (var ps in dsPhanSo)
                    if (ps.CompareTo(max) > 0)
                        max = ps;

                Console.WriteLine($"\nPhan so lon nhat: {max}");

                dsPhanSo.Sort();
                Console.WriteLine("\nDanh sach phan so sau khi sap xep tang dan:");
                foreach (var ps in dsPhanSo)
                    Console.Write(ps+"\t");
            
            }
        }
}
    
