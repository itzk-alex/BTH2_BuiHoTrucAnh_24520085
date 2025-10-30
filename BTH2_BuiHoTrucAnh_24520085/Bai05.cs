using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2_BuiHoTrucAnh_24520085
{
    internal class Bai05
    {
        protected class Khu_Dat
        {
            public string DiaDiem { get; set; }
            public long GiaBan { get; set; }
            public double DienTich { get; set; }

            public Khu_Dat(string dd, long gia = 0, double dt = 0)
            {
                DiaDiem = dd;
                GiaBan = gia;
                DienTich = dt;
            }
            public virtual void HienThi()
            {
                Console.Write($"Dia diem: {DiaDiem}\tGia ban: {GiaBan:N0},000,000 VND\tDien tich: {DienTich} m2");
            }
        }
        protected class Nha_Pho : Khu_Dat
        {
            public int NamXD { get; set; }
            public int SoTang { get; set; }

            public Nha_Pho(string dd, long gia, double dt, int namxd, int sotang) : base(dd,gia,dt)
            {
                NamXD = namxd;
                SoTang = sotang;
            }
            public override void HienThi()
            {
                base.HienThi();
                Console.Write($"\tNam xay dung: {NamXD}\tSo tang: {SoTang}");
            }
        }
        protected class Chung_Cu : Khu_Dat
        {
            public int Tang { get; set; }
            public Chung_Cu(string dd, long gia, double dt, int tang) : base(dd, gia, dt)
            {
                Tang = tang;
            }
            public override void HienThi()
            {
                base.HienThi();
                Console.Write($"\tTang: {Tang}");
            }
        }

        public static void Run()
        {
            Console.WriteLine("Nhap vao danh sach quan ly: ");
            List<Khu_Dat> DSQL = new List<Khu_Dat>();
            while (true)
            {
                Console.WriteLine("Phan loai nhu sau: 1.Khu Dat 2.Nha pho 3.Chung cu 0.Thoat danh sach");
                int n = int.Parse(Console.ReadLine());
                if (n == 0) break;

                string diadiem = "";
                long giaban = 0;
                double dientich = 0;

                try
                {
                    Console.Write("Dia diem: ");
                    diadiem = Console.ReadLine();
                    Console.Write("Gia ban (Trieu VND): ");
                    giaban = long.Parse(Console.ReadLine());
                    Console.Write("Dien tich (m2): ");
                    dientich = double.Parse(Console.ReadLine());
                }
                catch
                {
                    Console.WriteLine("Loi. Vui long nhap lai!");
                }
                switch (n)
                {
                    case 1:
                        DSQL.Add(new Khu_Dat(diadiem, giaban, dientich)); break;
                    case 2:
                        Console.Write("Nam xay dung: ");
                        int namxd = int.Parse(Console.ReadLine());
                        Console.Write("So tang: ");
                        int sotang = int.Parse(Console.ReadLine());
                        DSQL.Add(new Nha_Pho(diadiem, giaban, dientich, namxd, sotang));
                        break;
                    case 3:
                        Console.Write("Tang: ");
                        int tang = int.Parse(Console.ReadLine());
                        DSQL.Add(new Chung_Cu(diadiem, giaban, dientich, tang));
                        break;
                    default:
                        Console.WriteLine("Loai khong hop le. Bo qua");
                        break;
                }
            }
            if (DSQL.Count == 0)
            {
                Console.WriteLine("Danh sach rong. Ket thuc chuong trinh.");
                return;
            }
            Console.WriteLine("Danh sach quan ly: ");
                foreach (var bds in DSQL)
            {
                bds.HienThi();
                Console.WriteLine();
            }

            long tongKhuDat = 0;
            long tongNhaPho = 0;
            long tongChungCu = 0;

            foreach (var item in DSQL)
            {
                if (item is Nha_Pho)
                    tongNhaPho += item.GiaBan;
                else if (item is Chung_Cu)
                    tongChungCu += item.GiaBan;
                else
                    tongKhuDat += item.GiaBan;
            }

            Console.WriteLine("\n Tong gia ban theo loai:");
            Console.WriteLine($"- Khu dat: {tongKhuDat:N0},000,000 VND");
            Console.WriteLine($"- Nha pho: {tongNhaPho:N0},000,000 VND");
            Console.WriteLine($"- Chung cu: {tongChungCu:N0},000,000 VND");

            Console.WriteLine("== DANH SACH CAC BAT DONG SAN THEO YEU CAU: ");
            Console.WriteLine("- Khu dat co dien tich >100m2.");
            Console.WriteLine("- Nha pho co dien tich >60m2 va nam xay dung >2019");
            foreach (var item in DSQL)
            {
                if (item is Nha_Pho nhaPho)
                {
                    if (nhaPho.DienTich > 60 && nhaPho.NamXD >= 2019)
                    {
                        Console.Write("Nha pho: ");
                        nhaPho.HienThi();
                        Console.WriteLine();
                    }
                }
                else if (item is Khu_Dat khuDat && !(item is Chung_Cu)) 
                {
                    if (khuDat.DienTich > 100)
                    {
                        Console.Write("Khu dat: ");
                        khuDat.HienThi();
                        Console.WriteLine();
                    }
                }
            }
            Console.WriteLine("\nNhap thong tin can tim kiem: (Nha Pho, Chung Cu)");
            Console.Write("Dia diem can tim: ");
            string diaDiemTK = Console.ReadLine().ToLower();

            Console.Write("Gia ban toi da (Trieu VND): ");
            long giaTK = int.Parse(Console.ReadLine());

            Console.Write("Dien tich toi thieu (m2): ");
            double dtTK = double.Parse(Console.ReadLine());

            Console.WriteLine("\nKet qua tim kiem");
            bool timThay = false;

            foreach (var item in DSQL)
            {
                if (item is Nha_Pho || item is Chung_Cu)
                {
                    string diaDiemLower = item.DiaDiem.ToLower();
                    if (diaDiemLower.Contains(diaDiemTK) &&
                        item.GiaBan <= giaTK &&
                        item.DienTich >= dtTK)
                    {
                        item.HienThi();
                        Console.WriteLine();
                        timThay = true;
                    }
                }
            }

            if (!timThay)
            {
                Console.WriteLine("Khong tim thay bat dong san phu hop.");
            }


        }
    }
}
