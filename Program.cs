string? readResult = "";
int input = 0;
int number = 0;

Random secret = new Random();
number = secret.Next(1, 11);

Console.Clear();
Console.WriteLine("Welcome!");
Console.WriteLine("Pick a number between 1 and 10!: ");
readResult = Console.ReadLine();

while (true)
{
    if (!int.TryParse(readResult, out input) || input < 1 || input > 10)
    {
        Console.WriteLine("Please choose an appropriate number between 1 and 10: ");
        readResult = Console.ReadLine();
    }
    else
        break;
}

while (input != number)
{
    if (input < number)
        Console.WriteLine("Higher!");
    else
        Console.WriteLine("Lower!");

    readResult = Console.ReadLine();
    while (!int.TryParse(readResult, out input) || input < 1 || input > 10)
    {
        Console.WriteLine("Please choose an appropriate number between 1 and 10: ");
        readResult = Console.ReadLine();
    }
}

Console.WriteLine("Congratulations! You guessed the number!");