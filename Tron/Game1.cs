using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using static Tron.Shared;
namespace Tron
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Arena _arena = new Arena(40, 30);
        private CellType[,] _cells;
        private Texture2D _wallTexture, _trail1Texture, _trail2Texture, _powerUpTexture, _powerGapTexture, _floorTexture, _playerOneTexture, _playerTwoTexture;
        Credits _credits;
        public static Content_Manager AllContent;
        private StartMenu _startMenu;
        private Settings _settings;
        private bool activeGame;
        private bool settingsMenu;
        private MouseState previousMouseState;
        private Rectangle menuButtonRectangle;
        Rectangle _creditsRectangle;
        bool _creditsPlaying;
        float _creditsTimer;

        float _powerup_counter;
        float _powerup_spawntime;
        float _creditsMusicTimer;
        float _creditsMusicLength;
        bool _creditsMusicPlaying;
        SoundEffectInstance _creditsMusicInstance;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";

            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
        }

        protected override void Initialize()
        {
            IsMouseVisible = true;

            AllContent = new Content_Manager(Content);

            activeGame = false;
            settingsMenu = false;
            _creditsPlaying = false;

            // Start button
            Vector2 startRectangleDimensions = new Vector2(200, 100);

            Rectangle startRectangle = new Rectangle((int)((_graphics.PreferredBackBufferWidth / 2) - (startRectangleDimensions.X / 2)), (int)((_graphics.PreferredBackBufferHeight / 2) - (startRectangleDimensions.Y / 2)), (int)startRectangleDimensions.X, (int)startRectangleDimensions.Y);

            _startMenu = new StartMenu(startRectangle);

            // Shared settings / back button rectangle
            menuButtonRectangle = new Rectangle(10, 10, 100, 50);
            _credits = new Credits();

            // Settings class
            _settings = new Settings(Window, 0.4f);
            _creditsRectangle = new Rectangle(_graphics.PreferredBackBufferWidth - 10 - 100, _graphics.PreferredBackBufferHeight - 10 - 50, 100, 50);
            _powerup_spawntime = 5;
            _powerup_counter = 0;

            _creditsMusicTimer = 0;
            _creditsMusicLength = 15;
            _creditsMusicPlaying = false;
            _creditsMusicInstance = AllContent._creditsMusic.CreateInstance();


            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            // Load all assets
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
                if (mouseRectangle.Intersects(menuButtonRectangle) && !activeGame && _creditsPlaying == false)
                {
                    settingsMenu = !settingsMenu;
                }
                //turn on credits
                if(mouseRectangle.Intersects(_creditsRectangle) && !activeGame)
                {
                    _creditsPlaying = !_creditsPlaying;
                    _credits.startPosition = new Vector2(_graphics.PreferredBackBufferWidth/2 - 75, -50);
                    _creditsTimer = 15;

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
            //credits
            if (_creditsPlaying)
            {
                _creditsTimer -= deltaTime;
                if(_creditsTimer < 0)
                {
                    _creditsPlaying = false;
                }
                if (!_creditsMusicPlaying)
                {
                    _creditsMusicPlaying = true;
                    _creditsMusicInstance.Play();
                }
            }
            // MAIN MENU
            else if (!activeGame)
            {
                activeGame = _startMenu.GameStarted(
                    mouseState,
                    previousMouseState
                );
                if (_creditsMusicPlaying)
                {
                    _creditsMusicInstance.Stop();
                }
            }
            // COUNTDOWN
            else if (_startMenu.activeCountDown)
            {
                _startMenu.CountDown(deltaTime);
            }
            // ACTUAL GAME
            else
            {
                _powerup_counter += deltaTime;
                if(_powerup_counter > _powerup_spawntime)
                {
                    _powerup_counter = 0;
                    _arena.SpawnPowerUp();
                }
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
            else if (_creditsPlaying)
            {
                _credits.Draw(_spriteBatch, _graphics);
                _spriteBatch.Draw(AllContent._pressMain_Menu, _creditsRectangle, Color.White);
            }
            else if (!activeGame || _startMenu.activeCountDown)
            {
                _arena.Draw(_spriteBatch, AllContent._floor, AllContent._wall, AllContent._pressCredits, AllContent._pressCredits, AllContent._power_speed);
                _startMenu.Draw(_spriteBatch, activeGame, _graphics, _creditsRectangle);
            }
            else
            {
                // tron drawing logic goes here
                _arena.Draw(_spriteBatch, AllContent._floor, AllContent._wall, AllContent._pressCredits, AllContent._pressCredits, AllContent._power_speed);
            }
            

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}