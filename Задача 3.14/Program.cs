
Console.Write("Введите номер квартиры: ");
double y = Convert.ToDouble(Console.ReadLine());

double o;
o = (y / 54);
double p = Math.Round(o, 0);
double n;
n = y - (p - 1) * 54;
double x;
x = n / 6;
double b = Math.Round(x, 0);

Console.WriteLine($"Номер подъезда: {p}. Номер этажа (0 этаж - первый): {b}.");