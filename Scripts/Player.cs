using Godot;

public partial class Player : CharacterBody2D
{
    private const float CoyoteTime = 0.1f;
    private const float JumpBufferTime = 0.1f;

    private AnimatedSprite2D _sprite = null!;
    private float _coyoteTimer;
    private float _jumpBufferTimer;

    [Export]
    public float MoveSpeed { get; set; } = 120.0f;

    [Export]
    public float JumpVelocity { get; set; } = -320.0f;

    public override void _Ready()
    {
        _sprite = GetNode<AnimatedSprite2D>("Sprite");
        _sprite.SpriteFrames = BuildSpriteFrames();
        _sprite.Play("idle");
    }

    public override void _PhysicsProcess(double delta)
    {
        float dt = (float)delta;
        float direction = Input.GetAxis("move_left", "move_right");

        Vector2 velocity = Velocity;
        velocity.X = direction * MoveSpeed;

        if (!IsOnFloor())
        {
            velocity += GetGravity() * dt;
        }

        if (IsOnFloor())
        {
            _coyoteTimer = CoyoteTime;
        }
        else
        {
            _coyoteTimer = Mathf.Max(0.0f, _coyoteTimer - dt);
        }

        if (Input.IsActionJustPressed("jump"))
        {
            _jumpBufferTimer = JumpBufferTime;
        }
        else
        {
            _jumpBufferTimer = Mathf.Max(0.0f, _jumpBufferTimer - dt);
        }

        if (_coyoteTimer > 0.0f && _jumpBufferTimer > 0.0f)
        {
            velocity.Y = JumpVelocity;
            _coyoteTimer = 0.0f;
            _jumpBufferTimer = 0.0f;
            AudioManager.Instance.PlayJump();
        }

        Velocity = velocity;
        UpdateAnimation(direction);
        MoveAndSlide();
    }

    private void UpdateAnimation(float direction)
    {
        if (!IsOnFloor())
        {
            _sprite.Play("jump");
        }
        else if (Mathf.IsZeroApprox(direction))
        {
            _sprite.Play("idle");
        }
        else
        {
            _sprite.Play("run");
        }

        if (direction != 0.0f)
        {
            _sprite.FlipH = direction < 0.0f;
        }
    }

    private static SpriteFrames BuildSpriteFrames()
    {
        var frames = new SpriteFrames();
        AddAnimation(frames, "idle", "res://Assets/Characters/PlayerIdle.png", 6, 8.0f);
        AddAnimation(frames, "run", "res://Assets/Characters/PlayerRun.png", 6, 12.0f);
        AddAnimation(frames, "jump", "res://Assets/Characters/PlayerJump.png", 2, 8.0f);
        AddAnimation(frames, "hurt", "res://Assets/Characters/PlayerHurt.png", 3, 10.0f);
        return frames;
    }

    private static void AddAnimation(SpriteFrames frames, string name, string path, int frameCount, float fps)
    {
        var texture = GD.Load<Texture2D>(path);
        int frameWidth = texture.GetWidth() / frameCount;
        int frameHeight = texture.GetHeight();

        frames.AddAnimation(name);
        frames.SetAnimationSpeed(name, fps);
        frames.SetAnimationLoop(name, true);

        for (int i = 0; i < frameCount; i++)
        {
            var atlas = new AtlasTexture();
            atlas.Atlas = texture;
            atlas.Region = new Rect2(i * frameWidth, 0, frameWidth, frameHeight);
            frames.AddFrame(name, atlas);
        }
    }
}
