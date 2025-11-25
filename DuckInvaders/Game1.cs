using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using Microsoft.Xna.Framework.Media;
namespace DuckInvaders
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        public GameState gameState = GameState.Menu;
        Song _menuSound;
        public static SpriteFont GameFont { get; private set; }
        public static Texture2D BackgroundSprite { get; private set; }
        public static Texture2D GameBackgroundSprite { get; private set; }
        public static Texture2D[] Avatars { get; private set; }
        public static Texture2D MenuBackgroundTexture { get; private set; }

        private Texture2D[] _backgrounds;
        public static Texture2D HealthSymbol { get; private set; }
        
        public static int SelectedAvatarIndex { get; set; } = 0;

        //public static int SelectedAvatar { get; set; } = 0;
        public static int SelectedBackgroundIndex { get; set; } = 0;
        //public static int SelectedBackground { get; set; } = 0;
        private int _screenWidth = 1280;
        private int _screenHeight = 720;


        Menu _menu = new Menu(GameFont);
        HighScore _highScore = new HighScore(GameFont);
        private GamePlay _gamePlay;
        AvatarSelector _avatarSelector = new AvatarSelector(GameFont);
        BackgroundSelector _backgroundSelector = new BackgroundSelector(GameFont);
        Player _player;
        GameOver _gameOver;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
            _graphics.PreferredBackBufferWidth = _screenWidth;
            _graphics.PreferredBackBufferHeight = _screenHeight;
            _graphics.ApplyChanges();
        }

        protected override void Initialize()
        {
            _menuSound = Content.Load<Song>("MenuMusic");
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Play(_menuSound);
            MediaPlayer.Volume = 0.1f;
            _player = new Player(this);
            _gamePlay = new GamePlay(this, _player);
            base.Initialize();
        }

        protected override void LoadContent()
        {
            
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            BackgroundSprite = Content.Load<Texture2D>("Menubackground3");
            Avatars = new Texture2D[]
            {
                //Standardstorleken för avatarena är 128x128 pixlar
                Content.Load<Texture2D>("gadda"),
                Content.Load<Texture2D>("misse"),
                Content.Load<Texture2D>("riddare"),
            };
            _backgrounds  = new Texture2D[]
            {
                Content.Load<Texture2D>("gameBackground"),
                Content.Load<Texture2D>("gameBackground2"),
                Content.Load<Texture2D>("gameBackground3"),
            };
            MenuBackgroundTexture = Content.Load<Texture2D>("duckMenuBackground");
            GameBackgroundSprite = _backgrounds[SelectedBackgroundIndex];
            _player.LoadContent(Content);
            _player.SetAvatar(Avatars[SelectedAvatarIndex]);
            HealthSymbol = Content.Load<Texture2D>("HealthTexture");
            GameFont = Content.Load<SpriteFont>("font");
            _menu = new Menu(GameFont);
            _highScore = new HighScore(GameFont);
            _avatarSelector = new AvatarSelector(GameFont);
            _gameOver = new GameOver(GameFont, _player, _gamePlay);
            _backgroundSelector = new BackgroundSelector(GameFont);
            _menu.OnMenuOptionSelected += HandleMenuOptionSelected;
            _avatarSelector.OnMenuOptionSelected += HandleMenuOptionSelected;
            _highScore.OnMenuOptionSelected += HandleMenuOptionSelected;
            _backgroundSelector.OnMenuOptionSelected += HandleMenuOptionSelected;
            _gameOver.OnMenuOptionSelected += HandleMenuOptionSelected;



            Resolution.Init(GraphicsDevice, 800, 450);
            Duck.ScreenWidth = Resolution.VirtualWidth;
            Duck.ScreenHeight = Resolution.VirtualHeight;

        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                gameState = GameState.Menu;
            switch (gameState)
            {
                case GameState.Menu:
                    _menu.Update(this);
                    break;
                case GameState.Playing:
                    _gamePlay.Update(gameTime);
                    break;
                case GameState.AvatarSelector:
                    _avatarSelector.Update(this);
                    break;
                case GameState.BackgroundSelector:
                    _backgroundSelector.Update(this);
                    break;
                case GameState.HighScores:
                    _highScore.Update(this);
                    break;
                case GameState.GameOver:
                    _gameOver.Update(gameTime);
                    break;

            }

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            Resolution.Apply(GraphicsDevice);
            _spriteBatch.Begin(transformMatrix: Resolution.GetScaleMatrix(),
                samplerState: SamplerState.PointClamp);

            switch (gameState)
            {
                case GameState.Menu:
                    _menu.Draw(_spriteBatch);
                    break;
                case GameState.Playing:
                    _gamePlay.DrawGamePlay(_spriteBatch);
                    break;
                case GameState.AvatarSelector:
                    _avatarSelector.Draw(_spriteBatch);
                    break;
                case GameState.BackgroundSelector:
                    _backgroundSelector.Draw(_spriteBatch);
                    break;
                case GameState.HighScores:
                    _highScore.Draw(_spriteBatch);
                    break;
                case GameState.GameOver:
                    _gameOver.Draw(_spriteBatch);
                    break;

            }
            _spriteBatch.End();

            base.Draw(gameTime);
        }
        private void HandleMenuOptionSelected(string selectedOption)
        {
            switch (selectedOption)
            {
                case "Play":
                    _gamePlay.ResetGame();
                    _gamePlay.LoadContent(Content);
                    _player.SetAvatar(Avatars[SelectedAvatarIndex]);
                    _gamePlay.SetBackground(_backgrounds[SelectedBackgroundIndex]);
                    gameState = GameState.Playing;
                    break;
                case "ChangeAvatar":
                    _avatarSelector.ResetKeyboard();
                    gameState = GameState.AvatarSelector;
                    break;
                case "ChangeBackground":
                    _backgroundSelector.ResetKeyboard();
                    gameState = GameState.BackgroundSelector;
                    break;
                case "Highscores":
                    gameState = GameState.HighScores;
                    break;
                case "Exit":
                    Exit();
                    break;
                case "ReturnToMenu":
                    gameState = GameState.Menu;
                    break;
            }
        }
    }
}
