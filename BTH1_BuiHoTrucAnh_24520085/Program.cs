using BTH1_BuiHoTrucAnh_24520085_1_;
using System;

namespace BTH1_BuiHoTrucAnh_24520085
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("===Menu chon bai tap===");
            Console.WriteLine("1.Bai01");
            Console.WriteLine("2.Bai02");
            Console.WriteLine("3.Bai03");
            Console.WriteLine("4.Bai04");
            Console.WriteLine("5.Bai05");
            Console.WriteLine("6.Bai06");
            Console.Write("Chon bai tap: ");
            int choice = int.Parse(Console.ReadLine());
            Console.Clear();

            switch(choice)
            {
                case 1:
                    Bai01.Run();
                    break;
                case 2:
                    Bai02.Run();
                    break;
                case 3:
                    Bai03.Run();
                    break;
                case 4:
                    Bai04.Run();
                    break;
                case 5:
                    Bai05.Run();
                    break;
                case 6:
                    Bai06.Run();
                    break;
                case 0:
                    Console.WriteLine("Thoat chuong trinh");
                    break;
                default:
                    Console.WriteLine("Khong co bai tap nay");
                    break;
            }
            Console.Write("Nhan phim bat ky de thoat...");
            Console.ReadKey();
        }
    }
}