int input = int.Parse(Console.ReadLine());

if (input >= 0 && input <= 3)
{
    input += 5;
}
else if (input >= 4 && input <= 6)
{
    input += 15;
}
else
{
    input += 20;
}
Console.WriteLine(input);