string film = Console.ReadLine();
double rows = double.Parse(Console.ReadLine());
double seats = double.Parse(Console.ReadLine());

double price = 0;

if (film == "Premiere")
{
    price += 12.00;
}
else if (film == "Normal")
{
    price += 7.50;
}
else
{
    price += 5.00;
}
double totalPrice = rows * seats * price;
Console.WriteLine($"{totalPrice:f2}");