using Godot;

public partial class LevelManager : Node2D
{
    private const double InvulnerabilityDuration = 1.0;

    private Player _player = null!;
    private Vector2 _spawn;
    private bool _invulnerable;
    private double _invulnerableTime;
    private bool _gameOver;

    public override void _Ready()
    {
        _player = GetNode<Player>("Player");
        _spawn = _player.Position;

        foreach (Node child in GetChildren())
        {
            if (child is Area2D area && area.CollisionLayer == 4)
            {
                area.BodyEntered += OnHazardBodyEntered;
            }
        }

        GetNode<Area2D>("KillZone").BodyEntered += OnKillZoneBodyEntered;

        GameManager.Instance.GameOver += OnGameOver;
    }

    public override void _Process(double delta)
    {
        HandleInvulnerability(delta);
        HandleRestartInput();
    }

    public override void _ExitTree()
    {
        if (GodotObject.IsInstanceValid(GameManager.Instance))
        {
            GameManager.Instance.GameOver -= OnGameOver;
        }
    }

    private void HandleInvulnerability(double delta)
    {
        if (!_invulnerable)
        {
            return;
        }

        _invulnerableTime -= delta;
        if (_invulnerableTime <= 0.0)
        {
            _invulnerable = false;
        }
    }

    private void HandleRestartInput()
    {
        if (!_gameOver || !Input.IsActionJustPressed("restart"))
        {
            return;
        }

        GameManager.Instance.ResetRun();
        GetTree().ReloadCurrentScene();
    }

    private void OnHazardBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            RespawnPlayer();
        }
    }

    private void OnKillZoneBodyEntered(Node2D body)
    {
        if (body is Player)
        {
            RespawnPlayer();
        }
    }

    private void RespawnPlayer()
    {
        if (_invulnerable)
        {
            return;
        }

        GameManager.Instance.LoseLife();

        if (GameManager.Instance.Lives <= 0)
        {
            return;
        }

        _player.Position = _spawn;
        _player.Velocity = Vector2.Zero;
        _invulnerable = true;
        _invulnerableTime = InvulnerabilityDuration;
    }

    private void OnGameOver()
    {
        _gameOver = true;
        _player.SetPhysicsProcess(false);
    }
}
