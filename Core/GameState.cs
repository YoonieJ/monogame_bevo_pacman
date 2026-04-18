namespace monogame_bevo_pacman.Core;

public class GameState
{
    public ScreenType CurrentScreen { get; private set; } = ScreenType.Start;

    public bool IsGameplayActive => CurrentScreen == ScreenType.Gameplay;
    public bool IsPaused => CurrentScreen == ScreenType.Paused;
    public bool IsOnEndScreen => CurrentScreen is ScreenType.Win or ScreenType.Lose;

    // Moves from the start screen into active gameplay.
    public void StartGameplay()
    {
        CurrentScreen = ScreenType.Gameplay;
    }

    // Switches between gameplay and pause without changing the round state.
    public void TogglePause()
    {
        if (CurrentScreen == ScreenType.Gameplay)
        {
            CurrentScreen = ScreenType.Paused;
        }
        else if (CurrentScreen == ScreenType.Paused)
        {
            CurrentScreen = ScreenType.Gameplay;
        }
    }

    // Shows the win overlay after all collectibles are cleared.
    public void ShowWin()
    {
        CurrentScreen = ScreenType.Win;
    }

    // Shows the lose overlay after the player runs out of lives.
    public void ShowLose()
    {
        CurrentScreen = ScreenType.Lose;
    }

    // Starts gameplay immediately after rebuilding the round.
    public void RestartGameplay()
    {
        CurrentScreen = ScreenType.Gameplay;
    }
}
