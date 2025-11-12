using System;
using System.Collections.Generic;
using System.Drawing;
using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class Menu
{
    private KeyboardState currentKeyboard;
    private KeyboardState previousKeyboard;

    private SpriteFont _font;

    private List<string> options = new List<string>() { "Start game", "Options", "View List of Highscores", "Exit" };
    private int selectedOption = 0;
    
    private HighScore highScore;
    public Menu(HighScore highScore)
    {
        this.highScore = highScore;
    }

    public Menu(SpriteFont font)
    {
        _font = font;
    }

    private bool IsKeyPressed(Keys key)
    {
        return currentKeyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
    }

	public static void StartGame()
    {
        // TODO: Add your logic here
    }
    public void ViewHighscores(SpriteBatch spriteBatch)
    {
        highScore.Draw(spriteBatch);
        // TODO: Add your logic here
    }
    public static void ChooseOptions()
    {
        // TODO: Add your logic here
    }
    public static void Exit()
    {
        // TODO: Add your logic here
    }
    public static void DrawMenu(SpriteBatch _spriteBatch, GraphicsDeviceManager graphics)
    {
        _spriteBatch.Begin();

        // Draw your menu items here
        _spriteBatch.End();
    }
}
