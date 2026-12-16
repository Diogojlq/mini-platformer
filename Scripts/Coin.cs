using Godot;

public partial class Coin : Area2D
{
    private const double FrameDuration = 0.15;

    [Signal]
    public delegate void CollectedEventHandler();

    private Sprite2D _sprite = null!;
    private double _time;

    [Export]
    public int Value { get; set; } = 10;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite");
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        _time += delta;

        if (_time < FrameDuration)
        {
            return;
        }

        _time -= FrameDuration;
        _sprite.Frame = 1 - _sprite.Frame;
    }

    private void OnBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            GameManager.Instance.AddScore(Value);
            EmitSignal(SignalName.Collected);
            QueueFree();
        }
    }
}
