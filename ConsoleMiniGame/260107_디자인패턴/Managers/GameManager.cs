using System;

public class GameManager
{
    public static bool IsGameOver { get; set; }
    public const string GameName = "콘솔 게임 테스트";
    private PlayerCharacter _player;
    public static string PlayerName { get; set; }

    public void Run()
    {
        Init();
        
        while (!IsGameOver)
        {
            // 렌더링
            Console.Clear();
            SceneManager.Render();
            // 키입력 받고
            InputManager.GetUserInput();

            if (InputManager.GetKey(ConsoleKey.L))
            {
                SceneManager.Change("Log");
            }

            // 데이터 처리
            SceneManager.Update();
        }
    }

    private void Init()
    {
        IsGameOver = false;
        SceneManager.OnChangeScene += InputManager.ResetKey;
        _player = new PlayerCharacter();
        
        SceneManager.AddScene("Title", new TitleScene());
        SceneManager.AddScene("Story", new StoryScene());
        SceneManager.AddScene("Town", new TownScene(_player));
        SceneManager.AddScene("InputName", new InputNameScene());
        SceneManager.AddScene("Battle", new BattleScene());
        SceneManager.AddScene("Log", new LogScene());
        
        
        SceneManager.Change("Title");
        
        Console.CursorVisible = false;
        
        Debug.Log("게임 데이터 초기화 완료");
    }
}