using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace DuckInvaders
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private GameState gameState = GameState.Menu;
        public static SpriteFont GameFont {  get; private set; }
        public static Texture2D BackgroundSprite { get; private set; }

        Menu _menu = new Menu(GameFont);
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            BackgroundSprite = Content.Load<Texture2D>("background");
            GameFont = Content.Load<SpriteFont>("font");
            _menu.OnMenuOptionSelected += HandleMenuOptionSelected;

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            //var kb = Keyboard.GetState();
            
            switch (gameState)
            {
                case GameState.Menu:
                    _menu.MenuUpdate(this);
                    break;
                case GameState.Playing:
                    //TODO lägg till logik
                    break;
                    /*var font = Content.Load<SpriteFont>("Font");

                    var menuOptions = new string[] { "Start Game", "Highscore", "Exit" };
                    var selectedIndex = 0;*/
                   
            }
          
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();

            switch (gameState)
            {
                case GameState.Menu:
                    _menu.MenuDraw(_spriteBatch);
                    break;

                case GameState.Playing:
                    break;
            }


            _spriteBatch.End();

            base.Draw(gameTime);
        }
        private void HandleMenuOptionSelected(int selectedOption)
        {
            switch (selectedOption)
            {
                case 0:
                    gameState = GameState.Playing;
                    break;
                case 1:
                    break;
                case 2:
                    break;
                case 3:
                    Exit();
                    break;
            }
        }
    }
}
