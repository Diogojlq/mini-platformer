using Godot;

public partial class LevelManager : Node2D
{
    private const double InvulnerabilityDuration = 1.0;

    private Player _player = null!;
    private Vector2 _spawn;
    private bool _invulnerable;
    private double _invulnerableTime;
    private bool _finished;
    private int _remainingCoins;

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

            if (child is Coin coin)
            {
                coin.Collected += OnCoinCollected;
                _remainingCoins++;
            }
        }

        GetNode<Area2D>("KillZone").BodyEntered += OnKillZoneBodyEntered;

        GameManager.Instance.GameOver += OnGameOver;
        GameManager.Instance.Victory += OnVictory;
    }

    public override void _Process(double delta)
    {
        HandleInvulnerability(delta);
        HandleRestartInput();
    }

    public override void _ExitTree()
    {
        if (!GodotObject.IsInstanceValid(GameManager.Instance))
        {
            return;
        }

        GameManager.Instance.GameOver -= OnGameOver;
        GameManager.Instance.Victory -= OnVictory;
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
        if (!_finished || !Input.IsActionJustPressed("restart"))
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

        AudioManager.Instance.PlayHurt();
        _player.Position = _spawn;
        _player.Velocity = Vector2.Zero;
        _invulnerable = true;
        _invulnerableTime = InvulnerabilityDuration;
    }

    private void OnCoinCollected()
    {
        _remainingCoins--;

        if (_remainingCoins <= 0)
        {
            GameManager.Instance.CompleteLevel();
        }
    }

    private void OnGameOver()
    {
        _finished = true;
        _player.SetPhysicsProcess(false);
        AudioManager.Instance.PlayGameOver();
    }

    private void OnVictory()
    {
        _finished = true;
        _player.SetPhysicsProcess(false);
        AudioManager.Instance.PlayVictory();
    }
}
