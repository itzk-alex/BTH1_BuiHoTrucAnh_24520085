using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH1_BuiHoTrucAnh_24520085_1_
{
    internal class Bai01
    {
            //Ham tinh tong cac so le trong mang
            static int TongLe(int n, int[] a)
            {
                int sum = 0;
                for (int i = 0; i < n; i++)
                {
                    if (a[i] % 2 != 0)
                    {
                        sum += a[i];
                    }
                }
                return sum;
            }

            //Ham kiem tra so nguyen to
            static bool SoNguyenTo(int n)
            {
                if (n < 2) return false;
                for (int i = 2; i <= Math.Sqrt(n); i++)
                {
                    if (n % i == 0) return false;
                }
                return true;
            }

            //Ham kiem tra so chinh phuong
            static bool SoChinhPhuong(int n)
            {
                if (n < 0) return false;
                int sqrt = (int)Math.Sqrt(n);
                return (sqrt * sqrt == n);
            }

            //Ham tim so chinh phuong nho nhat trong mang
            static int SoChinhPhuongNhoNhat(int n, int[] a)
            {
                int min = int.MaxValue;
                bool found = false;
                for (int i = 0; i < n; i++)
                {
                    if (SoChinhPhuong(a[i]) && a[i] < min)
                    {
                        min = a[i];
                    }
                }
                return (min == int.MaxValue) ? -1 : min;
            }


        //Ham run
        public static void Run()
        {
            Console.WriteLine("Nhap so phan tu cua mang: ");
            int n = int.Parse(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("Mang rong!");
                return;
            }

            int[] a = new int[n];
            Random rand = new Random();
            for (int i = 0; i < n; i++)
            {
                a[i] = rand.Next(1, 101);
            }

            foreach (int i in a)
            {
                Console.Write(i + "\t");
            }
            Console.WriteLine();

            Console.WriteLine("Tong cac so le trong mang: " + TongLe(n, a));

            int cou = 0;
            for (int i = 0; i < n; i++)
            {
                if (SoNguyenTo(a[i]))
                {
                    cou++;
                }
            }
            Console.WriteLine("So luong so nguyen to trong mang: " + cou);

            if (SoChinhPhuongNhoNhat(n, a) != -1)
            {
                Console.WriteLine("So chinh phuong nho nhat trong mang: " + SoChinhPhuongNhoNhat(n, a));
            }
            else
            {
                Console.WriteLine("Khong co so chinh phuong trong mang");
            }
        }
            

    }
    
}
