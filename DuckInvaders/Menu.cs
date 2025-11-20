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

    private List<string> options = new List<string>() { "Start game", "Change Avatar", "Change Game Background", "View List of Highscores", "Exit" };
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
            InvokeOption(selectedOption);
        }
        //sätt previous till den här omgångens keyboard
        previousKeyboard = currentKeyboard;

    }
    private void InvokeOption(int position)
    {
        switch (selectedOption)
        {
            case 0:
                OnMenuOptionSelected?.Invoke("Play");
                break;
            case 1:
                OnMenuOptionSelected?.Invoke("ChangeAvatar");
                break;
            case 2:
                OnMenuOptionSelected?.Invoke("ChangeBackground");
                break;
            case 3:
                OnMenuOptionSelected?.Invoke("Highscores");
                break;
            case 4:
                OnMenuOptionSelected?.Invoke("Exit");
                break;
        }
    }

    public void Draw(SpriteBatch _spriteBatch)
    {
        //TODO: Kanske snygga till det här lite mer om vi får tid
        float scale = 0.5f;

        Vector2 position = new Vector2(150, 150);
        Vector2 shadowPosition = new Vector2(152, 152);
        float textSize = 1f;
        _spriteBatch.Draw(Game1.BackgroundSprite, new Vector2(-100, 0), null, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

        Texture2D rectTexture = new Texture2D(_spriteBatch.GraphicsDevice, 1, 1);
        rectTexture.SetData(new[] { Color.Gray });
        int menuWidth = options.Max().Length * 20;
        int menuHeight = options.Count * 50;
        Rectangle menuRect = new Rectangle(140, 140, menuWidth, menuHeight);
        _spriteBatch.Draw(rectTexture, menuRect, Color.Gray * 0.5f);

        for (int i = 0; i < options.Count; i++)
        {
            Color color = (selectedOption == i) ? Color.Red : Color.Orange;
            _spriteBatch.DrawString(_font, options[i], shadowPosition, Color.Black, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
            _spriteBatch.DrawString(_font, options[i], position, color, 0f, Vector2.Zero, textSize, SpriteEffects.None, 0f);
            position.Y += 50;
            shadowPosition.Y += 50;
        }

    }
}
