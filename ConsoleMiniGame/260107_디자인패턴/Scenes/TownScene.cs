

public class TownScene : Scene
{
    private Tile[,] _field = new Tile[15, 60];
    private PlayerCharacter _player;
    
    public TownScene(PlayerCharacter player) => Init(player);

    public void Init(PlayerCharacter player)
    {
        _player = player;
        
        for (int y = 0; y < _field.GetLength(0); y++)
        {
            for (int x = 0; x < _field.GetLength(1); x++)
            {
                Vector pos = new Vector(x, y);
                _field[y, x] = new Tile(pos);
            }
        }

    }
    
    

    public override void Enter()
    {
        _player.Field = _field;
        _player.Position = new Vector(4, 3);
        _field[_player.Position.Y, _player.Position.X].OnTileObject = _player;
        
        _field[2, 10].OnTileObject = new Wall(new Vector(2, 10));
        _field[2, 11].OnTileObject = new Wall(new Vector(2, 11));
        _field[2, 12].OnTileObject = new Wall(new Vector(2, 12));
        _field[2, 13].OnTileObject = new Wall(new Vector(2, 13));
        _field[2, 14].OnTileObject = new Wall(new Vector(2, 14));

        _field[3, 14].OnTileObject = new Wall(new Vector(3, 14));
        _field[4, 14].OnTileObject = new Wall(new Vector(4, 14));
        _field[5, 14].OnTileObject = new Wall(new Vector(5, 14));
        _field[6, 14].OnTileObject = new Wall(new Vector(9, 14));
        _field[7, 14].OnTileObject = new Wall(new Vector(10, 14));
        _field[8, 14].OnTileObject = new Wall(new Vector(11, 14));
        _field[9, 14].OnTileObject = new Wall(new Vector(12, 14));
        
        _field[12, 6].OnTileObject = new Wall(new Vector(12, 6));
        _field[12, 7].OnTileObject = new Wall(new Vector(12, 7));
        _field[12, 8].OnTileObject = new Wall(new Vector(12, 8));
        _field[12, 9].OnTileObject = new Wall(new Vector(12, 9));

        _field[8, 25].OnTileObject = new Wall(new Vector(8, 25));
        _field[9, 25].OnTileObject = new Wall(new Vector(9, 25));
        _field[10, 25].OnTileObject = new Wall(new Vector(10, 25));
        _field[11, 25].OnTileObject = new Wall(new Vector(11, 25));
        
        _field[10, 31].OnTileObject = new Wall(new Vector(10, 31));
        _field[10, 32].OnTileObject = new Wall(new Vector(10, 32));
        _field[10, 33].OnTileObject = new Wall(new Vector(10, 33));
        _field[10, 34].OnTileObject = new Wall(new Vector(10, 34));
        _field[10, 35].OnTileObject = new Wall(new Vector(10, 35));

        _field[12, 26].OnTileObject = new Wall(new Vector(12, 26));
        _field[12, 27].OnTileObject = new Wall(new Vector(12, 27));
        _field[12, 28].OnTileObject = new Wall(new Vector(12, 28));
        _field[12, 29].OnTileObject = new Wall(new Vector(12, 29));

        _field[9, 45].OnTileObject = new Wall(new Vector(9, 45));
        _field[10, 45].OnTileObject = new Wall(new Vector(10, 45));
        _field[11, 45].OnTileObject = new Wall(new Vector(11, 45));

        _field[12, 46].OnTileObject = new Wall(new Vector(12, 46));
        _field[12, 47].OnTileObject = new Wall(new Vector(12, 47));
        _field[12, 48].OnTileObject = new Wall(new Vector(12, 48));
        _field[12, 49].OnTileObject = new Wall(new Vector(12, 49));

        _field[3, 5].OnTileObject = new Potion() {Name = "Potion1"};
        _field[2, 15].OnTileObject = new Potion() {Name = "Potion2"};
        _field[7, 3].OnTileObject = new Potion() {Name = "Potion3"};
        _field[14, 19].OnTileObject = new Potion() {Name = "Potion4"};
        _field[4, 11].OnTileObject = new Monster("호랑이");
        _field[8, 20].OnTileObject = new Monster("호랑이");
        _field[14, 31].OnTileObject = new Monster("호랑이");
        _field[14, 51].OnTileObject = new Monster("보스");

        
        Debug.Log("타운 씬 진입");
    }

    public override void Update()
    {
        _player.Update();
    }

    public override void Render()
    {
        PrintField();
        _player.Render();
    }

    public override void Exit()
    {
        _field[_player.Position.Y, _player.Position.X].OnTileObject = null;
        _player.Field = null;
    }
    
    private void PrintField()
    {
        int height = _field.GetLength(0);
        int width = _field.GetLength(1);
        Console.Write("+");
        for (int i = 0; i < width; i++)
            Console.Write("-");
        Console.WriteLine("+");
        
        for (int j = 0; j < height; j++)
        {
            Console.Write("|");
            for (int i = 0; i < width; i++)
            {
                _field[j, i].Print();
            }
            Console.WriteLine("|");
        }
        
        Console.Write("+");
        for (int i = 0; i < width; i++)
            Console.Write("-");
        Console.WriteLine("+");
    }
}