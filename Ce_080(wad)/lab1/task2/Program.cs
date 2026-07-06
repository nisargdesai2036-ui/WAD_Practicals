// See https://aka.ms/new-console-template for more information
Random random = new Random();
int secret = random.Next(1, 11);
while (true)
{
    Console.WriteLine("guess the number:");
    int guess = Convert.ToInt32(Console.ReadLine());
    if (guess == secret)
    {
        Console.WriteLine("you guess the secret number " + secret);
        break;
    }
    if(guess > secret)
    {
        Console.WriteLine("Too high");
    }
    else
    {
        Console.WriteLine("too low");
    }
}
Console.WriteLine("Game over");
