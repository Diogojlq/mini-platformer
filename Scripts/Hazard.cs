using Godot;

public partial class Hazard : Area2D
{
    private const double FrameDuration = 0.15;

    private Sprite2D _sprite = null!;
    private double _time;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite");
    }

    public override void _Process(double delta)
    {
        _time += delta;

        if (_time < FrameDuration)
        {
            return;
        }

        _time -= FrameDuration;
        _sprite.Frame = (_sprite.Frame + 1) % 5;
    }
}
