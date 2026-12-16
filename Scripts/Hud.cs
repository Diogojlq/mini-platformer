using Godot;

public partial class Hud : CanvasLayer
{
    private Label _scoreLabel = null!;
    private Label _livesLabel = null!;
    private Label _deathTitle = null!;
    private Label _deathHint = null!;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("Root/ScoreLabel");
        _livesLabel = GetNode<Label>("Root/LivesLabel");
        _deathTitle = GetNode<Label>("Root/DeathTitle");
        _deathHint = GetNode<Label>("Root/DeathHint");

        GameManager.Instance.ScoreChanged += OnScoreChanged;
        GameManager.Instance.LivesChanged += OnLivesChanged;
        GameManager.Instance.GameOver += OnGameOver;

        _scoreLabel.Text = $"Score: {GameManager.Instance.Score}";
        _livesLabel.Text = $"Lives: {GameManager.Instance.Lives}";
    }

    public override void _ExitTree()
    {
        if (!GodotObject.IsInstanceValid(GameManager.Instance))
        {
            return;
        }

        GameManager.Instance.ScoreChanged -= OnScoreChanged;
        GameManager.Instance.LivesChanged -= OnLivesChanged;
        GameManager.Instance.GameOver -= OnGameOver;
    }

    private void OnScoreChanged(int score)
    {
        _scoreLabel.Text = $"Score: {score}";
    }

    private void OnLivesChanged(int lives)
    {
        _livesLabel.Text = $"Lives: {lives}";
    }

    private void OnGameOver()
    {
        _deathTitle.Visible = true;
        _deathHint.Visible = true;
    }
}
