using Godot;

public partial class Hud : CanvasLayer
{
    private Label _scoreLabel = null!;
    private Label _livesLabel = null!;

    public override void _Ready()
    {
        _scoreLabel = GetNode<Label>("Root/ScoreLabel");
        _livesLabel = GetNode<Label>("Root/LivesLabel");

        GameManager.Instance.ScoreChanged += OnScoreChanged;
        GameManager.Instance.LivesChanged += OnLivesChanged;

        _scoreLabel.Text = $"Score: {GameManager.Instance.Score}";
        _livesLabel.Text = $"Lives: {GameManager.Instance.Lives}";
    }

    private void OnScoreChanged(int score)
    {
        _scoreLabel.Text = $"Score: {score}";
    }

    private void OnLivesChanged(int lives)
    {
        _livesLabel.Text = $"Lives: {lives}";
    }
}
