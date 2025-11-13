using System;
using System.Collections.Generic;
using System.Linq;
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
    public event Action<string> OnMenuOptionSelected;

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

    public void MenuUpdate(Game1 game)
    {
        //Kollar vad nuvarande tilltånd är för keyboard
        currentKeyboard = Keyboard.GetState();

        //Minskar selectedOption om vi trycker på uppåtpil
        if (IsKeyPressed(Keys.Up))
        {
            selectedOption--;
        }

        //Ökar selectedOption om vi trycker på nedåtpil
        if (IsKeyPressed(Keys.Down))
        {
            selectedOption++;
        }

        //Säkerställer att vi inte är utanför "längden" på listan av options
        if (selectedOption < 0)
        {
            selectedOption = options.Count - 1;
        }
        else if (selectedOption >= options.Count)
        {
            selectedOption = 0;
        }

        //Väljer ett menyval med "Enter" -> går till case och logik beroende på vilket option
        if (IsKeyPressed(Keys.Enter))
        {
            switch (selectedOption)
            {
                case 0:
                    OnMenuOptionSelected?.Invoke("Play");
                    break;
                case 1:
                    OnMenuOptionSelected?.Invoke("Options");
                    break;
                case 2:
                    OnMenuOptionSelected?.Invoke("Highscores");
                    break;
                case 3:
                    OnMenuOptionSelected?.Invoke("Exit");
                    break;
            }
            /* Här triggas eventet som hanterar menyvalet, 
             behåller ändå switchen utifall vi vill ha någon särskild logik innan vi kallar på eventet
            och kommer in i GameState för menyvalet
             */
        }

        //sätt previous till den här omgångens keyboard
        previousKeyboard = currentKeyboard;

    }

    public void MenuDraw(SpriteBatch _spriteBatch)
    {
        //TODO: Kanske snygga till det här lite mer om vi får tid
        float scale = 0.5f;

        Vector2 position = new Vector2(150, 150);
        _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

        Texture2D rectTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
        rectTexture.SetData(new[] { Color.Gray });
        int menuWidth = options.Max().Length * 20;
        int menuHeight = options.Count * 50;
        Rectangle menuRect = new Rectangle(140, 140, menuWidth, menuHeight);
        _spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);

        for (int i = 0; i < options.Count; i++)
        {
            Color color = (selectedOption == i) ? Color.Black : Color.White;
            _spriteBatch.DrawString(Game1.GameFont, options[i], position, color);
            position.Y += 50;
        }

    }

    public static void StartGame()
    {
        // TODO: Add your logic here
    }
    public void ViewHighscores(SpriteBatch spriteBatch)
    {
        //highScore.Draw(spriteBatch);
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
