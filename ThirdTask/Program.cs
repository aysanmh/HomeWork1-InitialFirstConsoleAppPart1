int secretNumber =  4;

//get user's guess
Console.WriteLine("Guess a number[0-10]: ");
int userGuess = Convert.ToInt32(Console.ReadLine());
Console.Clear();


//check user's guess
while(userGuess != secretNumber)
{
    for(int i = 5; i > 0; i--)
    {
        Console.WriteLine($"{i}: Try Again: ");
        userGuess = Convert.ToInt32(Console.ReadLine());
        Console.Clear();
        if(userGuess == secretNumber) break;

    }
    break;
}

if(userGuess == secretNumber)
    Console.WriteLine($"Congratulations!You have found the number:{userGuess}.");

else
    Console.WriteLine($"Game Over. The number was : {secretNumber}.");






