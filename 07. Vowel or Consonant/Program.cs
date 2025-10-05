char input = char.Parse(Console.ReadLine());

if (input == 'A' || input == 'a' || input == 'E' || input == 'e' || input == 'I' || input == 'i' || input == 'O' || input == 'o' || input == 'U' || input == 'u')
{
    Console.WriteLine("Vowel");
}
else
{
    Console.WriteLine("Consonant");
}