using System.Globalization;

int player_dice_roll;
int opponent_dice_roll;
int player_point = 0;
int opponent_points = 0;

Random random = new Random();

for (int i = 0; i < 10; i++)
{
    Console.Write("Press any key to roll the dice ");
    Console.ReadKey();
    player_dice_roll= random.Next(1,7);
    Console.WriteLine();
    Console.Write($"You rolled a: {player_dice_roll}");

    opponent_dice_roll=random.Next(1,7);
    Console.WriteLine();
    Console.WriteLine($"Opponent rolled a: {opponent_dice_roll}");

    if (player_dice_roll > opponent_dice_roll)
    {
        player_point++;
        Console.WriteLine("You win this round");
    } else if (player_dice_roll < opponent_dice_roll)
    {
        opponent_points++;
        Console.WriteLine("Opponent wins this round");
    } else
    {
        Console.WriteLine("Draw");
    }

    Console.WriteLine($"You have {player_point} points while your opponent has {opponent_points} points");
    Console.WriteLine();
}

 if (player_point > opponent_points)
    {
        Console.WriteLine($"You win with a total of {player_point} points");
    } else if (opponent_points > player_point)
    {
        Console.WriteLine($"Your opponent wins with {opponent_points} points");
    } else
    {
        Console.WriteLine("It's a tie");
    }
