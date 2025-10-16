using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH1_BuiHoTrucAnh_24520085_1_
{
    internal class Bai04
    {
        public static void Run()
        {
            Console.Write("Nhap vao thang: ");
            int m = int.Parse(Console.ReadLine());
            if (m < 1 || m > 12)
            {
                Console.WriteLine("Thang khong hop le!");
                return;
            }
            Console.Write("Nhap vao nam: ");
            int y = int.Parse(Console.ReadLine());
            if (y < 1)
            {
                Console.WriteLine("Nam khong hop le!");
                return;
            }

            int days = DateTime.DaysInMonth(y,m);
            Console.WriteLine($"Thang {m} nam {y} co {days} ngay.");

        }
    }
}
