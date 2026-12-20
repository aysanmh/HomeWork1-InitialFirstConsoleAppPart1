
Console.WriteLine("Enter a number: ");
int n = Convert.ToInt32(Console.ReadLine());
Console.Clear();
int sum = 0;


while(n < 1)
{
    Console.WriteLine("Invalid input.\nEnter a positive number: ");
    n = Convert.ToInt32(Console.ReadLine());
    Console.Clear();
}

for(int i = 0; i < n; i++)
{
    if(i % 2 != 0)
        sum+=i;
    else
        continue;
    Console.Write($"{i} ");

}
Console.WriteLine($"\nSum : {sum}");
