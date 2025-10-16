using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH1_BuiHoTrucAnh_24520085_1_
{
    internal class Bai05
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
                    string thu = "";
                    switch (thisDate.DayOfWeek)
                    {
                        case DayOfWeek.Sunday:
                            thu = "Chu Nhat";
                            break;
                        case DayOfWeek.Monday:
                            thu = "Thu Hai";
                            break;
                        case DayOfWeek.Tuesday:
                            thu = "Thu Ba";
                            break;
                        case DayOfWeek.Wednesday:
                            thu = "Thu Tu";
                            break;
                        case DayOfWeek.Thursday:
                            thu = "Thu Nam";
                            break;
                        case DayOfWeek.Friday:
                            thu = "Thu Sau";
                            break;
                        case DayOfWeek.Saturday:
                            thu = "Thu Bay";
                            break;
                    }
                    Console.WriteLine($"Ngay {thisDate:dd/MM/yyyy} la ngay {thu}.");
                }
                catch (Exception)
                {
                    Console.WriteLine("Ngay khong hop le!");
                }
            }
    }
}
