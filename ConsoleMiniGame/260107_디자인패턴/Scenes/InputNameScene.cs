
public class InputNameScene : Scene
{
    private string _playerName;
    private bool _isNameEntered = false;


    public override void Enter()
    {
    }

    public override void Update()
    {
        GameObject.PlayerName = Console.ReadLine();
        GameManager.PlayerName = _playerName;
        _isNameEntered = true;
        SceneManager.Change("Town");
    }

    public override void Render()
    {
        Console.SetCursorPosition(5, 5);
        Console.Write("이름을 입력하세요: ");
    }

    public override void Exit()
    {
    }
}