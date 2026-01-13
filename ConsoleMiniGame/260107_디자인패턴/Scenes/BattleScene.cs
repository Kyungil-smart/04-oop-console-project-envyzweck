
public class BattleScene :  Scene
{
    public BattleScene()
    {
        
    }
    private PlayerCharacter player;
    private Monster monster;
    
    public BattleScene(PlayerCharacter player, Monster monster)
        {
            this.player = player;
            this.monster = monster;
        }
    public override void Enter()
    {
    }

    public override void Update()
    {
    }

    public override void Render()
    {
        Console.Clear();
        PrintField(15, 60);
        int fightText = Console.WindowWidth / 2 - 9; 
        Console.SetCursorPosition(fightText, 1);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine("Fight!");
        Console.ResetColor();
        
        Console.SetCursorPosition(5, 5);
        Console.WriteLine($"{GameObject.PlayerName} ☻ HP:{player.Health.Value}");
        
        Console.SetCursorPosition(Console.WindowWidth / 2 - 2, 5);
        Console.WriteLine("VS");
        
        Console.SetCursorPosition(Console.WindowWidth - 20, 5);
        Console.WriteLine($"{monster.Name} ■ HP:{monster.Health}");

    }

    public override void Exit()
    {
    }
    
    private void PrintField(int height, int width)
    {
        Console.Write("+");
        for (int i = 0; i < width; i++)
            Console.Write("-");
        Console.WriteLine("+");

        for (int j = 0; j < height; j++)
        {
            Console.Write("|");
            for (int i = 0; i < width; i++)
                Console.Write(" "); 
            Console.WriteLine("|");
        }

        Console.Write("+");
        for (int i = 0; i < width; i++)
            Console.Write("-");
        Console.WriteLine("+");
    }

    
}