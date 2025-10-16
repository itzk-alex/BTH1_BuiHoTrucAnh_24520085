using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BTH1_BuiHoTrucAnh_24520085_1_
{
    internal class Bai06
    {
            //Ham xuat ma tran
            static void XuatMaTran(int[,] a)
            {
                for (int i = 0; i < a.GetLength(0); i++)
                {
                    for (int j = 0; j < a.GetLength(1); j++)
                    {
                        Console.Write(a[i, j] + "\t");
                    }
                    Console.WriteLine();
                }
            }
            //Ham tim phan tu lon nhat 
            static int TimMax(int[,] a)
            {
                int max = a[0, 0];
                foreach (int x in a)
                {
                    if (x > max) max = x;
                }
                return max;
            }

            //Ham tim phan tu nho nhat
            static int TimMin(int[,] a)
            {
                int min = a[0, 0];
                foreach (int x in a)
                {
                    if (x < min) min = x;
                }
                return min;
            }

            //Ham tim dong co tong lon nhat
            static int DongCoTongLonNhat(int[,] a)
            {
                int maxSum = int.MinValue;
                int rowIndex = -1;
                for (int i = 0; i < a.GetLength(0); i++)
                {
                    int sum = 0;
                    for (int j = 0; j < a.GetLength(1); j++)
                    {
                        sum += a[i, j];
                    }
                    if (sum > maxSum)
                    {
                        maxSum = sum;
                        rowIndex = i;
                    }
                }
                return rowIndex;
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

            //Ham tinh tong cac so khong phai la so nguyen to
            static int TongKhongPhaiLaSoNguyenTo(int[,] a)
            {
                int sum = 0;
                foreach (int x in a)
                {
                    if (!SoNguyenTo(x))
                    {
                        sum += x;
                    }
                }
                return sum;
            }

            //Ham xoa dong k
            static int[,] XoaDongK(int[,] a, int k)
            {
                int n = a.GetLength(0);
                int m = a.GetLength(1);

                if (k<0 || k >= n) return a;

                int [,] b = new int[n - 1, m];
                int row = 0;

                for (int i=0; i < n; i++)
                {
                    if (i == k) continue;
                    for (int j=0; j < m; j++)
                    {
                        b[row, j] = a[i, j];
                    }
                    row++;
                }
                return b;
            }

            //Ham xoa cot chua phan tu lon nhat
            static int[,] XoaCotChuaPhanTuLonNhat(int[,] a)
            {
                int n = a.GetLength(0);
                int m = a.GetLength(1);
                int max = TimMax(a);

                int col = -1;
                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        if (a[i, j] == max)
                        {
                            col = j;
                            break;
                        }
                    }
                    if (col != -1) break;
                }

                if (col == -1) return a;

                int[,] b = new int[n, m - 1];
                for (int i = 0; i < n; i++)
                {
                    int newCol = 0;
                    for (int j = 0; j < m; j++)
                    {
                        if (j == col) continue;
                        b[i, newCol] = a[i, j];
                        newCol++;
                    }
                }
                return b;
            }

            //Ham tinh tong dong
            static int TimTongDong(int[,] a, int row)
            {
                int sum = 0;
                for (int j = 0; j < a.GetLength(1); j++)
                {
                    sum += a[row, j];
                }
                return sum;
            }

            //Ham run
            public static void Run()
            {
                Console.Write("Nhap so dong: ");
                int n = int.Parse(Console.ReadLine());
                Console.Write("Nhap so cot: ");
                int m = int.Parse(Console.ReadLine());

                Random rand = new Random();
                int[,] a = new int[n, m];

                for (int i = 0; i < n; i++)
                {
                    for (int j = 0; j < m; j++)
                    {
                        a[i, j] = rand.Next(1, 101);
                    }
                }
                Console.WriteLine("Ma tran vua tao:");
                XuatMaTran(a);

                Console.WriteLine($"\nPhan tu lon nhat: {TimMax(a)}");
                Console.WriteLine($"Phan tu nho nhat: {TimMin(a)}");

                int dongMax = DongCoTongLonNhat(a);
                Console.WriteLine($"Dong co tong lon nhat: {dongMax} (Tong: {TimTongDong(a, dongMax)})");

                Console.WriteLine($"Tong cac phan tu khong phai la so nguyen to: {TongKhongPhaiLaSoNguyenTo(a)}");

                Console.Write("\nNhap dong can xoa (1..n): ");
                int k = int.Parse(Console.ReadLine());
                a = XoaDongK(a, k - 1);
                Console.WriteLine("Ma tran sau khi xoa dong:");
                XuatMaTran(a);

                a = XoaCotChuaPhanTuLonNhat(a);
                Console.WriteLine("Ma tran sau khi xoa cot chua phan tu lon nhat:");
                XuatMaTran(a);

            }

    }
}
