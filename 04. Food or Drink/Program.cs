//"curry", "noodles", "sushi", "spaghetti" or "bread" => "food"
//"tea", "water", "coffee" or "juice" => "drink"
//"unknown"

using System.Globalization;

string input = Console.ReadLine();

if (input == "curry" || input == "noodles" || input == "sushi" || input == "spaghetti" || input == "bread")
{
    Console.WriteLine("food");
}
else if (input == "tea" || input == "water" || input == "coffee" || input == "juice")
{
    Console.WriteLine("drink");
}
else
{
    Console.WriteLine("unknown");
}