// Task 1

// int n = Convert.ToInt32(Console.ReadLine());

// int Evencount(int a)
// {
//     int cnt = 0;

//     for (int i = a; i > 0; i /= 10)
//     {
//         int digit = i % 10;

//         if (digit % 2 == 0)
//         {
//             cnt++;
//         }
//     }

//     return cnt;
// }

// int Oddcount(int a)
// {
//     int cnt = 0;

//     for (int i = a; i > 0; i /= 10)
//     {
//         int digit = i % 10;

//         if (digit % 2 != 0)
//         {
//             cnt++;
//         }
//     }

//     return cnt;
// }

// int Digitcount(int a)
// {
//     int cnt = 0;

//     for (int i = a; i > 0; i /= 10)
//     {
//         cnt++;
//     }

//     return cnt;
// }

// int SumDigit(int a)
// {
//     int sum = 0;

//     for (int i = a; i > 0; i /= 10)
//     {
//         sum += i % 10;
//     }

//     return sum;
// }

// Console.WriteLine($"Even:{Evencount(n)}");
// Console.WriteLine($"Odd:{Oddcount(n)}");
// Console.WriteLine($"Digit:{Digitcount(n)}");
// Console.WriteLine($"Sum:{SumDigit(n)}");

// Task 2

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());

// int sum(int a, int b)
// {
//     return a+b;
// }
// int minus(int a, int b)
// {
//     return a-b;
// }
// int zarb(int a, int b)
// {
//     return a*b;
// }
// int taksim(int a,int b)
// {
//     return a/b;
// }

// Console.WriteLine("add: " + sum(a,b));
// Console.WriteLine("Subtract: " + minus(a,b));
// Console.WriteLine("Multiply: " + zarb(a,b));
// Console.WriteLine("Division: " + taksim(a,b));

//Task 3

// int n = Convert.ToInt32(Console.ReadLine());

// int max(int a)
// {
//     int max2 = -9999;
//     for(int i = n ; i > 0 ; i /= 10)
//     {
//         int m = i%10;
//         if (max2 < m)
//         {
//             max2 = m;
//         }
//     }
//     return max2;
// }

// int min(int a)
// {
//     int min2 = 999999;
//     for(int i = n ; i > 0 ; i /= 10)
//     {
//         int m = i%10;
//         if(min2 > m)
//         {
//             min2 = m;
//         }
//     }
//     return min2;
// }

// int mx = max(n);
// int mn = min(n);   
// Console.WriteLine($"{mn} + {mx} = {mx + mn}");

// Task 4

// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());

// int pow(int x , int y)
// {
//     int m = (int)Math.Pow(x, y);
//     return m;
// }

// Console.WriteLine(pow(x,y));

// Task 5

// int x = Convert.ToInt32(Console.ReadLine());
// int y = Convert.ToInt32(Console.ReadLine());

// void Swap(ref int a , ref int b)
// {
//     int c = a;
//     a = b;
//     b = c;
// }

// Swap(ref x , ref y);
// Console.WriteLine($"x = {x}");
// Console.WriteLine($"y = {y}");

// Task 6

// int a = Convert.ToInt32(Console.ReadLine());

// int delitel(int n)
// {
//     for(int i = 1 ; i < n ; i++)
//     {
//         if (n % i == 0)
//         {
//             Console.Write(i + " ");
//         }
//     }
//     return n;
// }
// Console.WriteLine(delitel(a));

// Task 7

// int[] a = {1 , 2 , 3};

// void zzzzz(int[] n, ref int b)
// {
//     for(int i = 0 ; i < n.Length ; i++)
//     {
//         n[i] += b;
//     }
// }

// int m = Convert.ToInt32(Console.ReadLine());

// zzzzz(a, ref m);

// for(int i = 0 ; i < a.Length ; i++)
// {
//     Console.Write(a[i] + " "); 
// }

// Task 8

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int c = Convert.ToInt32(Console.ReadLine());
// int d = Convert.ToInt32(Console.ReadLine());

// int Minnumber(int a,int b,int c,int d,int min = 99999)
// {
//     if(min > a)
//     {
//         min = a;
//     }
//     if(min > b)
//     {
//         min = b;
//     }
//     if(min > c)
//     {
//         min = c;
//     }
//     if(min > d)
//     {
//         min = d;
//     }
// return min;
// }
// int min = 99999;
// min = Minnumber(a,b,c,d,min);
// Console.WriteLine(min);

// Task 9

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int min = 99999;

// int minnumber(int a,int b,int min = 999999)
// {
//     if (min > a)
//     {
//         min = a;
//     }
//     if (min > b)
//     {
//         min = b;
//     }
//     return min;
// }

// min = minnumber(a,b,min);
// Console.WriteLine(min);

// Task 10

// int a = Convert.ToInt32(Console.ReadLine());
// int b = Convert.ToInt32(Console.ReadLine());
// int max = -99999;

// int maxnumber(int a,int b,int max = -99999)
// {
//     if(max < a)
//     {
//         max = a;
//     }
//     if(max < b)
//     {
//         max = b;
//     }
//     return max;
// }
// max = maxnumber(a,b,max);
// Console.WriteLine(max);

