using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH1_BuiHoTrucAnh_24520085_1_
{
    internal class Bai03
    {
            public static void Run()
            {
                Console.Write("Nhap ngay: ");
                int d = int.Parse(Console.ReadLine());
                Console.Write("Nhap thang: ");
                int m = int.Parse(Console.ReadLine());
                Console.Write("Nhap nam: ");
                int y = int.Parse(Console.ReadLine());

                try
                {
                    DateTime thisDate = new DateTime(y, m, d);
                    Console.WriteLine($"Ngay {thisDate:dd/MM/yyyy} hop le!");
                }
                catch
                {
                    Console.WriteLine("Ngay khong hop le!");
                }


            }
    }
}
