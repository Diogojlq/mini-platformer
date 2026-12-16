using Godot;

public partial class GameManager : Node
{
    public const int StartingLives = 3;

    public static GameManager Instance { get; private set; } = null!;

    [Signal]
    public delegate void ScoreChangedEventHandler(int score);

    [Signal]
    public delegate void LivesChangedEventHandler(int lives);

    [Signal]
    public delegate void GameOverEventHandler();

    [Signal]
    public delegate void VictoryEventHandler();

    public int Score { get; private set; }

    public int Lives { get; private set; } = StartingLives;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        Score += amount;
        EmitSignal(SignalName.ScoreChanged, Score);
    }

    public void LoseLife()
    {
        if (Lives <= 0)
        {
            return;
        }

        Lives--;
        EmitSignal(SignalName.LivesChanged, Lives);

        if (Lives <= 0)
        {
            EmitSignal(SignalName.GameOver);
        }
    }

    public void ResetRun()
    {
        Score = 0;
        Lives = StartingLives;
        EmitSignal(SignalName.ScoreChanged, Score);
        EmitSignal(SignalName.LivesChanged, Lives);
    }

    public void CompleteLevel()
    {
        EmitSignal(SignalName.Victory);
    }
}
