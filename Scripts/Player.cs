using Godot;

public partial class Player : CharacterBody2D
{
    private const double WalkFrameDuration = 0.15;

    private Sprite2D _sprite = null!;
    private double _walkTime;

    [Export]
    public float MoveSpeed { get; set; } = 120.0f;

    [Export]
    public float JumpVelocity { get; set; } = -320.0f;

    public override void _Ready()
    {
        _sprite = GetNode<Sprite2D>("Sprite");
    }

    public override void _PhysicsProcess(double delta)
    {
        float direction = Input.GetAxis("move_left", "move_right");

        Vector2 velocity = Velocity;
        velocity.X = direction * MoveSpeed;

        if (!IsOnFloor())
        {
            velocity += GetGravity() * (float)delta;
        }

        if (Input.IsActionJustPressed("jump") && IsOnFloor())
        {
            velocity.Y = JumpVelocity;
        }

        Velocity = velocity;
        UpdateSprite(direction, delta);
        MoveAndSlide();
    }

    private void UpdateSprite(float direction, double delta)
    {
        if (Mathf.IsZeroApprox(direction))
        {
            _sprite.Frame = 0;
            _walkTime = 0.0;
            return;
        }

        _sprite.FlipH = direction > 0.0f;
        _walkTime += delta;

        if (_walkTime < WalkFrameDuration)
        {
            return;
        }

        _walkTime -= WalkFrameDuration;
        _sprite.Frame = _sprite.Frame == 0 ? 1 : 0;
    }
}
