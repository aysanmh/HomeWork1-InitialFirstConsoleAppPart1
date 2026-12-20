
//get user's age
Console.WriteLine("Enter your age: ");
int userAge =  Convert.ToInt32(Console.ReadLine());

//check invalid input
while(userAge < 0)
{

    Console.WriteLine("Enter valid age: ");
    userAge =  Convert.ToInt32(Console.ReadLine());

}

//get user's name
Console.WriteLine("Enter your name: ");
string userName = Console.ReadLine();

//check invalid input
while(string.IsNullOrWhiteSpace(userName) || userName.Any(char.IsDigit))
{
    Console.WriteLine("Enter valid name:  ");
    userName = Console.ReadLine();

}

Console.WriteLine($"Hello, {userName}.You are {userAge} years old.");
