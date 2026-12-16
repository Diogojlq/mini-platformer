using Godot;

public partial class AudioManager : Node
{
    public static AudioManager Instance { get; private set; } = null!;

    private AudioStreamPlayer _jumpPlayer = null!;
    private AudioStreamPlayer _coinPlayer = null!;
    private AudioStreamPlayer _hurtPlayer = null!;
    private AudioStreamPlayer _gameOverPlayer = null!;
    private AudioStreamPlayer _victoryPlayer = null!;

    public override void _EnterTree()
    {
        Instance = this;
    }

    public override void _Ready()
    {
        _jumpPlayer = CreatePlayer("res://Assets/Audio/jump.wav");
        _coinPlayer = CreatePlayer("res://Assets/Audio/coin.wav");
        _hurtPlayer = CreatePlayer("res://Assets/Audio/hurt.wav");
        _gameOverPlayer = CreatePlayer("res://Assets/Audio/game_over.wav");
        _victoryPlayer = CreatePlayer("res://Assets/Audio/victory.wav");
    }

    public void PlayJump()
    {
        _jumpPlayer.Play();
    }

    public void PlayCoin()
    {
        _coinPlayer.Play();
    }

    public void PlayHurt()
    {
        _hurtPlayer.Play();
    }

    public void PlayGameOver()
    {
        _gameOverPlayer.Play();
    }

    public void PlayVictory()
    {
        _victoryPlayer.Play();
    }

    private AudioStreamPlayer CreatePlayer(string path)
    {
        var player = new AudioStreamPlayer
        {
            Stream = GD.Load<AudioStream>(path)
        };
        AddChild(player);
        return player;
    }
}
