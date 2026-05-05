using System;
using Sandbox;

public sealed class MenuSceneManager : Component
{
    protected override void OnStart()
    {
    }

    public void StartGame()
    {
        Game.ActiveScene.LoadFromFile("scenes/snake_game.scene");
    }

    public void OpenSettings()
    {
        // TODO: Open settings menu or use s&box overlay
    }
}
