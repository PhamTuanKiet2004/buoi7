/*//in ra cac so le tu 1-200
Console.WriteLine("cac so le tu 1 den 200:");
for (int i = 1; i <= 200; i++)
{
    if (i % 2 != 0)
    {
        Console.WriteLine(" "+i);
    }
}
//in ra cac so chan tu 200 den 500
Console.WriteLine("Cac so chan tu 200 den 500 la:");
for (int i = 200; i <= 500; i++)
{
    if (i % 2 == 0)
    {
        Console.WriteLine(" "+i);
    }
}
//in ra cac so chi het cho 3 trong khoang 500 den 100
Console.WriteLine("Cac so chia het cho 3 trong khoang 500-100 la:");
for (int i = 500; i >= 100; i--)
{
    if (i % 3 == 0)
    {
        Console.WriteLine(" "+i);
    }
}

// in ra 1 hinh tam giac bang dau *

for (int i = 1; i <= 7; i++)
{
    for (int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine(" ");
}

string sao = "*";
for (int i = 0; i < 4; i++)
{
    Console.WriteLine(sao);
    sao += "*";
}

int gt=1;
for (int i = 1; i <= 3; i++)
{
    gt *= i;
}
Console.WriteLine(gt);
for (int i = 1; i <= 9; i++)
{
    Console.WriteLine($"Bang cuu chuong {i}");
    for (int j = 1; j <= 9; j++)
    {
        Console.WriteLine($"{i}*{j} = {i*j}");
    }
}

// thuat toan sap xep noi bot
//
//Nhap vao 1 so, ktra xem so nay phai so chinh phuong khong, so chinh phuong la so khac binh phuon len bang no
int num = int.Parse(Console.ReadLine());
bool laSoChinhPhuong = true;
for (int i = 2; i * i <=num; i++)
{
    if (num % i == 0)
    {
        laSoChinhPhuong = false;
    }
}

if (laSoChinhPhuong)
{
    Console.WriteLine("La so chinh phuong");
}
else
{
    Console.WriteLine("khong la so chinh phuong");
}
// nhap vao 1 so n, in ra danh sach cac so tu 0 den n
int a = int.Parse(Console.ReadLine());
for (int i = 0; i <= a; i++)
{
    Console.WriteLine(i);
}
// nhap vao m, n, in ra ds cac so n den m
int m = int.Parse(Console.ReadLine());
int n = int.Parse(Console.ReadLine());
for (int i = n; i <= m; i++)
{
    Console.WriteLine(i);
}
//nhap b,c in ra tong cac so chan tu b den c
int b = int.Parse(Console.ReadLine());
int c =  int.Parse(Console.ReadLine());
int tong = 0;
for (int i = b; i <= c; i++)
{
    if (i % 2 == 0)
    {
        tong += i;
    }
}
Console.WriteLine(tong);*/

// in ra cac so chan tu 1 den 20
/*int p = 1;
while (p < 21)
{
    Console.WriteLine(p);
    p++;
}*/
// tong cac so le nho hon 50
/*int a = 0;
int tong = 0;
while (a < 51)
{
    if (a % 2 != 0)
    {
        tong += a;
    }

    a++;
}
Console.WriteLine(tong);*/

// bai 1 
Console.WriteLine("===bai 1===");
int a = 1;
while (a < 11)
{
    Console.WriteLine(a);
    a++;
}
//bai 2
Console.WriteLine("===bai 2===");
int b = 10;
while(b>0){
    Console.WriteLine(b);
    b--;
}
//bai 3
Console.WriteLine("===bai 3===");
int c = 0;
while (c % 2 == 0 && c < 21)
{
    Console.WriteLine(c);
    c+=2;
}
// bai4
Console.WriteLine("===bai 4===");
int d = 1;
while (d % 2 != 0 && d < 20)
{
    Console.WriteLine(d);
    d += 2;
}
//bai5
Console.WriteLine("===bai 5===");
int bai5 = 5;
while (bai5 <= 50)
{
    Console.WriteLine(bai5);
    bai5 += 5;
}
//bai6
Console.WriteLine("===bai 6===");
int bai6 = 1;
while (bai6 <= 100)
{
    Console.WriteLine($"Lan lap {bai6}");
    bai6++;
}
//bai7
Console.WriteLine("===bai 7===");
int bai7 = 50;
while (bai7 >= 0)
{
    Console.WriteLine(bai7);
    bai7--;
}
//bai 8
Console.WriteLine("===bai 8===");
int bai8 = 1;

while (bai8 <= 30) 
{
    if (bai8 % 3 == 0) 
    {
        Console.WriteLine(bai8); 
    }
    
    bai8++; 
}
//bai 9
Console.WriteLine("===bai 9===");
int bai9 = 1;
while (bai9 <= 100)
{
    if (bai9 % 5 == 0)
    {
        Console.WriteLine(bai9);
    }
    bai9++;
}
//bai10
Console.WriteLine("===bai 10===");
int bai10 = 100;
while (bai10 >= 0)
{
    Console.WriteLine(bai10);
    bai10-=10;
}
//bai11
Console.WriteLine("===bai 11===");
int bai11=1;
int tong = 0;
while (bai11 <= 10)
{
    tong += bai11;
    bai11++;
}
Console.WriteLine($"Ket qua tong tu 1 den 10: {tong}");
//bai12
Console.WriteLine("===bai 12===");
int bai12=1;
int tong12 = 0;
while (bai12 <= 100)
{
    tong12 += bai12;
    bai12++;
}
Console.WriteLine($"Ket qua tong tu 1 den 100: {tong12}");
//bai13
Console.WriteLine("===bai 13===");
int bai13=1;
int tong13 = 0;
while (bai13 <= 100)
{
    if (bai13 % 2 == 0)
    {
        tong13 += bai13;
    }
    bai13++;
}
Console.WriteLine($"Ket qua tong cac so chan tu 1 den 100:  {tong13}");
//bai14
Console.WriteLine("===bai 14===");
int bai14 = 1;
int tong14 = 0;
while (bai14 <= 100)
{
    if (bai14 % 2 != 0)
    {
        tong14 += bai14;
    }
    bai14++;
}
Console.WriteLine($"Ket qua tong cac so le tu 1 den 100: {tong14}");
//bai15
Console.WriteLine("===bai 15===");
int bai15 = 1;
int tich = 1;
while (bai15 <= 5)
{
    tich*=bai15;
    bai15++;
}
Console.WriteLine($"Ket qua tich 1*2*3*4*5: {tich}");
//bai16
Console.WriteLine("===bai 16===");
int n=1;
int tong16 = 0;
while (n <= 20)
{
    tong16 += n;
    n++;
}
Console.WriteLine($"Ket qua tong tu 1 den 20: {tong16}");
//bai 17
Console.WriteLine("===bai 17===");
int bai17 = 1;
int dem = 0;
while (bai17 <= 100)
{
    if (bai17 % 7 == 0)
    {
        dem += 1;
    }
    bai17++;
}
Console.WriteLine($"co {dem} chia het cho 7 tu 1 den 100");
// bai 18
Console.WriteLine("===bai 18===");
int bai18 = 1;
int tong18 = 0;
while (bai18 <= 50)
{
    if (bai18 % 3 == 0)
    {
        tong += bai18;
    }
    bai18++;
}
Console.WriteLine($"tong cac so chia het cho 3 tu 1 den 50 = {tong18}");
//bai 19
Console.WriteLine("===bai 19===");
int bai19 = 2;
int tong19 = 0;
while (bai19 <= 100)
{
    tong19+=bai19;
    bai19+=2;
}
Console.WriteLine($"tong 2+4+6+..+100: {tong19}");
// bai 20
Console.WriteLine("===bai 20===");
int bai20 = 1;
int tong20 = 0;
while(bai20<=99){
    tong20 += bai20;
    bai20+=2;
}
Console.WriteLine($"tong 1+3+...+99 = : {tong20}");
// bai 21
Console.WriteLine("===bai 21===");
int n21 = int.Parse(Console.ReadLine());
int i = 1;
if (n == 0)
{
    Console.WriteLine("n=0");
}
else
{
    Console.WriteLine("Cac so tu 1 den n la: ");
    while (i <= n21)
    {
        Console.WriteLine(i);
        i++;
    }
}
//bai22
Console.WriteLine("===bai 22===");
int n22 = int.Parse(Console.ReadLine());
int i22 = 1;
Console.WriteLine("Cac so tu n ve 1 la: ");
while (n22>=i22)
{
    Console.WriteLine(n22);
    n22--;
}
//bai23
Console.WriteLine("===bai 23===");
int bai23 = 30;
Console.WriteLine("cac so tu 30 ve 0: ");
while (bai23 >= 0)
{
    Console.WriteLine(bai23);
    bai23--;
}
//bai 24
Console.WriteLine("===bai 24===");
int bai24 = 1;
int gt = 1;
while (bai24 <= 6)
{
    gt *= bai24;
    bai24++;
}
Console.WriteLine($"Giai thua cua 6 la: {gt}");
//bai25
Console.WriteLine("===bai 25===");
int bai25 = 1;
int tong25 = 0;
while (bai25 <= 100)
{

        tong25 += bai25;

    if (tong25 >= 100)
    {
        Console.WriteLine($"So nho nhat de tong tu 1 den so do lon hon 100 la: {bai25}");
        break;
    }
    bai25++;
}
// bai 26
Console.WriteLine("===bai 26===");
string sao = "*";
int i26 = 1;
while (i26 <= 5)
{
    Console.WriteLine(sao);
    i26++;
    sao += "*";
}
// bai 27
Console.WriteLine("===bai 27===");
int dong = 1;
while (dong <= 5)
{
    int cot = 1;
    while (cot <= 6 - dong)
    {
        Console.Write("*");
        cot++;
    }
    Console.WriteLine();
    dong++;
}
//bai 28
Console.WriteLine("===bai 28===");
int bai28 = 5;
int i28 = 1;
while (i28 <= bai28)
{
    int a28 = 1;
    while (a28 <= 5)
    {
        Console.Write("*");
        a28++;
    }
    Console.WriteLine();
    i28++;
}
//bai 29
Console.WriteLine("===bai 29===");
int bai29 = 2;
int i29 = 1;
while (i29 <= 10)
{
    Console.WriteLine($"2*{i29} = {2 * i29}");
    i29++;
}
//bai30
Console.WriteLine("===bai 30===");
int bai30 = 2;
while (bai30 <= 9)
{
    Console.WriteLine($"Bang cuu chuong {bai30}");
    int i30 = 1;
    while (i30 <= 10)
    {
        Console.WriteLine($"{bai30}*{i30} = {bai30 * i30}");
        i30++;
    }
    bai30++;
}



