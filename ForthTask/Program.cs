string secretWord = "CSharp";
int count = 0;

Console.WriteLine("Guess the word: ");
string userGuess  = Console.ReadLine();
Console.Clear();

while(userGuess != secretWord)
{
    Console.WriteLine("Try Again: ");
    userGuess  = Console.ReadLine();
    count++;
    Console.Clear();
}

Console.WriteLine($"Congratulations! You have guessed the word \"{userGuess}\" correctly after {count} attempt(s).");
