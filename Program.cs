Console.Clear();

Random dice = new();

int[] rolls = new int[3];
for (int i = 0; i<rolls.Length;i++)
{
    rolls[i] = dice.Next(1,7);
}

Console.Write("THR0WING DICES");
for(int i = 0;i<3;i++)
{
    System.Threading.Thread.Sleep(800);
    Console.Write(".");
}
Console.WriteLine("\n");

String[] position = {"FIRST","SEC0ND","THIRD"};

for(int i = 0;i<rolls.Length;i++)
{
    Console.Write($"THR0WING {position[i]} DICE:");
    
    for(int j = 0; j<3; j++)
    {
    System.Threading.Thread.Sleep(800);
    Console.Write(".");
    }
    Console.WriteLine($"{rolls[i]}");
}

int totalPoints = rolls[0] + rolls[1] + rolls[2];

if ((rolls[0] == rolls[1]) || (rolls[0] == rolls[2]) ||(rolls[1] == rolls[2]))
{
    if((rolls[0] == rolls[1]) && (rolls[1] == rolls[2]))
    {
        Console.WriteLine("JACKP0T! +6");
        totalPoints = totalPoints + 6;
    }
    else
    {
        Console.WriteLine("B0NUS! +2");
        totalPoints = totalPoints + 2;
    }
}

Console.Write($"SC0RE: {totalPoints}");
for (int i = 0; i < 3; i++)
{
    Console.Write(".");                
    System.Threading.Thread.Sleep(500); 
    
    Console.Write("\b \b");            
    System.Threading.Thread.Sleep(500); 
}
Console.WriteLine(".");

if (totalPoints >=15)
{
    Console.WriteLine("Y0U W0N!");
}
else
{
    Console.WriteLine("Y0U L0SE!");
}