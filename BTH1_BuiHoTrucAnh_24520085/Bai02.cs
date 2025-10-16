using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH1_BuiHoTrucAnh_24520085_1_
{
    internal class Bai02
    {

        //Ham kiem tra so nguyen to
        static bool IsPrime(int x)
        {
            if (x < 2) return false;
            for (int i = 2; i <= Math.Sqrt(x); i++)
            {
                if (x % i == 0) return false;
            }
            return true;
        }

        //Ham run
        public static void Run()
        {
            Console.Write("Nhap vao so nguyen duong n: ");
            int n = int.Parse(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("Vui long nhap so nguyen duong lon hon 0.");
                return;
            }

            int sum = 0;
            for (int i = 2; i < n; i++)
            {
                if (IsPrime(i))
                {
                    sum += i;
                }
            }

            Console.WriteLine($"Tong cac so nguyen to nho hon {n} la: {sum}");
        }
    
        
    }
}
