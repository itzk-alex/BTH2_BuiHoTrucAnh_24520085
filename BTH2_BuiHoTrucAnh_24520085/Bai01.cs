using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH2_BuiHoTrucAnh_24520085
{
    class Bai01
    {
        public static int Run()
        {
            Console.WriteLine("Nhap vao thang/nam: (vi du: 1/2025)");
            string input = Console.ReadLine();
            if (DateTime.TryParse(input, out DateTime date))
            {
                Console.WriteLine($"Ngay hop le: {date.ToString("MM/yyyy")}");
            }
            else
            {
                Console.WriteLine("Thang/nam khong hop le.");
                return 0;
            }

            int days = DateTime.DaysInMonth(date.Year, date.Month);
            
            int firstDay = (int)(new DateTime(date.Year, date.Month, 1).DayOfWeek);

            Console.WriteLine("Sun \tMon \tTue \tWed \tThu \tFri \tSat");
            int idx = 0;
            while (idx < firstDay)
            {
                Console.Write("\t");
                idx++;
            }
            int day = 1;
            while (day <= days)
            {
                Console.Write(day);
                if (++idx % 7 == 0)
                {
                    Console.WriteLine();
                    idx = 0;
                }
                else
                {
                    Console.Write("\t");
                }
                day++;
            }
            return 0;
        }
    }
}
