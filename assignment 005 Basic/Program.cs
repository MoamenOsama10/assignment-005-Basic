using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace assignment_005_Basic
{
    internal class Program
    {
        #region 1+2
        //static void Swap(ref int a,ref int b)
        //{
        //    int temp = a;
        //    a = b;
        //    b = temp;
        //}
        #endregion
        #region 3
        //static void Fun(int Num1,int Num2, out int sum, out int sub) 
        //{ 
        //sum = Num1 + Num2;
        //    sub = Num1 - Num2;
        //    Console.WriteLine(sum);
        //    Console.WriteLine(sub);
        //}
        #endregion
        #region 4
        //static int SumDigits(int Number)
        //{
        //int sum = 0;
        //    while(Number != 0)
        //    {
        //        sum += Number % 10;Number /= 10;
        //    }
        //    return sum;

        //}
        #endregion
        #region 5
        //static bool IsPrime(int Number)
        //{
        //    if (Number < 2) { return false; }
        //    for (int i = 2; i < Number; i++)
        //    { if (i % Number == 0)
        //        { 
        //        return false;
        //        }  }
        //    return true;
        //}
        #endregion
        #region 6
        //static void MinMaxArray(int[]arr,ref int Max, ref int Min)
        //{
        //    if (arr == null) { return; }
        //    Max = arr[0];
        //    Min = arr[0];
        //    for (int i = 0; i < arr.Length; i++)
        //    {
        //        if (arr[i] > Max)
        //        {
        //            Max = arr[i];
        //        }
        //        if (arr[i] < Min)
        //        {
        //            Min = arr[i];
        //        }
        //    }
        //}
        #endregion
        #region 7
        //static string changechar(string text, int index, char M)
        //{
        //text=text.Remove(index, 1).Insert(index, M.ToString());
        //    return text;

        //}

        #endregion
        static void Main(string[] args)
        {
            #region 1+2
            //int a = 10;
            //int b = 20;
            //Console.WriteLine($"Before Swap: a = {a}, b = {b}");
            //Swap(ref a, ref b);
            //Console.WriteLine($"After Swap: a = {a}, b = {b}");
            #endregion
            #region 3
            //int Sum,Sub;
            //int Number1=int.Parse(Console.ReadLine());
            //int Number2=int.Parse(Console.ReadLine());
            //Console.WriteLine("--");
            //Fun(Number1,Number2,out  Sum,out  Sub);
            //Console.WriteLine("--");
            //Console.WriteLine(Sub);
            //Console.WriteLine("--");
            //Console.WriteLine(Sum);
            #endregion
            #region 4
            //int Fun= SumDigits(1234);
            //  Console.WriteLine(Fun);
            #endregion
            #region 5
            //bool Fun = IsPrime(7);
            //Console.WriteLine(Fun);
            #endregion
            #region 6
            //int Max = 0,Min=0;
            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            //MinMaxArray(arr,ref Max,ref Min);
            //Console.WriteLine(Max);
            //Console.WriteLine(Min);
            #endregion
            #region 7
            //string Fun = changechar("Messi", 0, 'm');
            //Console.WriteLine(Fun);
            #endregion
        }
    }
}
