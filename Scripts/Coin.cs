using Godot;

public partial class Coin : Area2D
{
    private const double FrameDuration = 0.15;

    [Signal]
    public delegate void CollectedEventHandler();

    private Sprite2D _sprite = null!;
    private double _time;
    private bool _collected;

    [Export]
    public int Value { get; set; } = 10;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite");
        BodyEntered += OnBodyEntered;
    }

    public override void _Process(double delta)
    {
        if (_collected)
        {
            return;
        }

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
        if (_collected || body is not Player)
        {
            return;
        }

        _collected = true;
        GameManager.Instance.AddScore(Value);
        EmitSignal(SignalName.Collected);
        AudioManager.Instance.PlayCoin();
        AnimateCollect();
    }

    private void AnimateCollect()
    {
        _sprite.Scale = Vector2.One;

        Tween tween = CreateTween();
        tween.TweenProperty(_sprite, "scale", new Vector2(1.6f, 1.6f), 0.12);
        tween.Parallel().TweenProperty(_sprite, "modulate:a", 0.0f, 0.12);
        tween.TweenCallback(Callable.From(QueueFree));
    }
}
