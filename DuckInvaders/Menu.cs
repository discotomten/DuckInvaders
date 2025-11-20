using System;
using System.Collections.Generic;
using System.Linq;
using DuckInvaders;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

public class Menu
{
    protected KeyboardState previousKeyboard;
    protected KeyboardState currentKeyboard;

    private SpriteFont _font;

    private List<string> options = new List<string>() { "Start game", "Change Avatar", "Change Game Background", "View List of Highscores", "Exit" };
    protected int selectedOption = 0;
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
    public Menu() { }

    protected virtual bool IsKeyPressed(Keys key)
    {
        return currentKeyboard.IsKeyDown(key) && previousKeyboard.IsKeyUp(key);
    }

    public virtual void Update(Game1 game)
    {
        currentKeyboard = Keyboard.GetState();

        if (IsKeyPressed(Keys.Up))
        {
            selectedOption--;
        }

        if (IsKeyPressed(Keys.Down))
        {
            selectedOption++;
        }

        if (selectedOption < 0)
        {
            selectedOption = options.Count - 1;
        }
        else if (selectedOption >= options.Count)
        {
            selectedOption = 0;
        }

        if (IsKeyPressed(Keys.Enter))
        {
            InvokeOption(selectedOption);
        }
        previousKeyboard = currentKeyboard;

    }
    protected virtual void InvokeOption(int position)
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

    public virtual void Draw(SpriteBatch _spriteBatch)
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
