using System.ComponentModel.DataAnnotations;

Console.OutputEncoding = System.Text.Encoding.UTF8; 
Console.WriteLine("Nhập 3 số nguyên");
int a = 0, b = 0, c = 0;
Console.WriteLine("Nhập số a");
a=int.Parse(Console.ReadLine());
Console.WriteLine("Nhập số b");
b=int.Parse(Console.ReadLine());
Console.WriteLine("Nhập số c");
c=int.Parse(Console.ReadLine());

int sum = a + b + c;
int av=sum/3;
int max = a;
int min = a;

//tổng 3 số nguyên
Console.WriteLine($"Tổng 3 số nguyên là: {sum}");
//TBC 3 số nguyên
Console.WriteLine($"TBC 3 số là: {av}");
//số lớn nhất
if (b > max)
     max=b;
if (c > max)
     max=c;
Console.WriteLine($"MAX là: {max}");
//số nhỏ nhất
if (b < min)
     min=b;
if (c < min)
    min=c;
Console.WriteLine($"MAX là: {min}");