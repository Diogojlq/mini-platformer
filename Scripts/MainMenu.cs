using Godot;

public partial class MainMenu : Control
{
    public override void _Ready()
    {
        GetNode<Button>("CenterContainer/VBoxContainer/PlayButton").Pressed += OnPlayPressed;
        GetNode<Button>("CenterContainer/VBoxContainer/QuitButton").Pressed += OnQuitPressed;
    }

    private void OnPlayPressed()
    {
        GameManager.Instance.ResetRun();
        GetTree().ChangeSceneToFile("res://Scenes/Level1.tscn");
    }

    private void OnQuitPressed()
    {
        GetTree().Quit();
    }
}
