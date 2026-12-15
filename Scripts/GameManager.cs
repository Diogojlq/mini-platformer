using Godot;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; } = null!;

    [Signal]
    public delegate void ScoreChangedEventHandler(int score);

    public int Score { get; private set; }

    public override void _EnterTree()
    {
        Instance = this;
    }

    public void AddScore(int amount)
    {
        Score += amount;
        EmitSignal(SignalName.ScoreChanged, Score);
    }
}
