using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using static Tron.Shared;
namespace Tron
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Arena _arena = new Arena(20, 20);
        private CellType[,] _cells;
        private Texture2D _wallTexture, _trail1Texture, _trail2Texture, _powerUpTexture, _powerGapTexture, _floorTexture, _playerOneTexture, _playerTwoTexture;
        public static Content_Manager AllContent;
        private StartMenu _startMenu;
        private Settings _settings;
        private bool activeGame;
        private bool settingsMenu;
        private MouseState previousMouseState;
        private Rectangle menuButtonRectangle;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
        }

        protected override void Initialize()
        {
            _graphics.PreferredBackBufferHeight = 600;
            _graphics.PreferredBackBufferWidth = 800;
            IsMouseVisible = true;

            activeGame = false;
            settingsMenu = false;

            // Start button
            Vector2 startRectangleDimensions = new Vector2(200, 100);

            Rectangle startRectangle = new Rectangle((int)((_graphics.PreferredBackBufferWidth / 2) - (startRectangleDimensions.X / 2)), (int)((_graphics.PreferredBackBufferHeight / 2) - (startRectangleDimensions.Y / 2)), (int)startRectangleDimensions.X, (int)startRectangleDimensions.Y);

            _startMenu = new StartMenu(startRectangle);

            // Shared settings / back button rectangle
            menuButtonRectangle = new Rectangle(10, 10, 100, 50);

            // Settings class
            _settings = new Settings(Window, 0.4f);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _wallTexture = Content.Load<Texture2D>("wall");
            _floorTexture = Content.Load<Texture2D>("floor");
            _powerGapTexture = Content.Load<Texture2D>("power_gap");
            _powerUpTexture = Content.Load<Texture2D>("power_speed");
            // Load all assets
            AllContent = new Content_Manager(Content);
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed ||
                Keyboard.GetState().IsKeyDown(Keys.Escape))
            {
                Exit();
            }

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;

            MouseState mouseState = Mouse.GetState();
            KeyboardState keyboardState = Keyboard.GetState();

            if (mouseState.LeftButton == ButtonState.Pressed &&
                previousMouseState.LeftButton == ButtonState.Released)
            {
                Rectangle mouseRectangle = new Rectangle(mouseState.X,mouseState.Y,1,1);

                // Toggle settings menu
                if (mouseRectangle.Intersects(menuButtonRectangle) &&
                    !activeGame)
                {
                    settingsMenu = !settingsMenu;
                }
            }

            // SETTINGS MENU
            if (settingsMenu)
            {
                _settings.settingsLogic(
                    mouseState,
                    previousMouseState,
                    keyboardState
                );
            }
            // MAIN MENU
            else if (!activeGame)
            {
                activeGame = _startMenu.GameStarted(
                    mouseState,
                    previousMouseState
                );
            }
            // COUNTDOWN
            else if (_startMenu.activeCountDown)
            {
                _startMenu.CountDown(deltaTime);
            }
            // ACTUAL GAME
            else
            {
                // gameplay will go here
            }

            previousMouseState = mouseState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();

            if (settingsMenu)
            {
                _settings.Draw(_spriteBatch, _graphics, menuButtonRectangle);
                
            }
            else if (!activeGame || _startMenu.activeCountDown)
            {
                _startMenu.Draw(_spriteBatch, activeGame, _graphics);
            }
            else
            {
                // tron drawing logic goes here
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}