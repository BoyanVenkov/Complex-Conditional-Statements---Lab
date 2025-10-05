string product = Console.ReadLine();
string weekday  = Console.ReadLine();

if (weekday == "Weekday")
{
    if (product == "Banana")
    {
        Console.WriteLine("2.50");
        return;
    }
    else if (product == "Kiwi")
    {
        Console.WriteLine("2.20");
        return;
    }
    else if (product == "Apple")
    {
        Console.WriteLine("1.30");
        return;
    }
}
else if(weekday == "Weekend")
{
    if (product == "Banana")
    {
        Console.WriteLine("2.70");
        return;
    }
    else if (product == "Kiwi")
    {
        Console.WriteLine("3.00");
        return;
    }
    else if (product == "Apple")
    {
        Console.WriteLine("1.60");
        return;
    }
}