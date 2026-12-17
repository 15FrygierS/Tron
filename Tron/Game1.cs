using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using static Tron.Shared;
namespace Tron
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Arena _arena = new Arena(40, 30);
        private CellType[,] _cells;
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
        bool _creditsMusicPlaying;
        SoundEffectInstance _creditsMusicInstance;
        public Bike _player1;
        public Bike _player2;
        bool player1win;
        bool player2win;
        Rectangle restartRec;
        Rectangle winTextRec;
        Rectangle _returnToMainMenuRec;
        Point winTextDimensions;
        Point player1StartPos;
        Point player2StartPos;
        int player1Score;
        int player2Score;
        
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

            

            // Shared settings / back button rectangle
            menuButtonRectangle = new Rectangle(10, 10, 100, 50);
            _credits = new Credits();

            // Settings class
            _settings = new Settings(Window, 0.4f);
            _creditsRectangle = new Rectangle(_graphics.PreferredBackBufferWidth - 10 - 100, _graphics.PreferredBackBufferHeight - 10 - 50, 100, 50);
            _powerup_spawntime = 3;
            _powerup_counter = 0;

            _creditsMusicPlaying = false;
            _creditsMusicInstance = AllContent._creditsMusic.CreateInstance();

            player1StartPos = new Point(0, 15);
            player2StartPos = new Point(39, 15);

            _player1 = new Bike(player1StartPos, Direction.Right, Color.White, Keys.W, Keys.S, Keys.A, Keys.D, AllContent._player1Texture );
            _player2 = new Bike(player2StartPos, Direction.Left, Color.White, Keys.I, Keys.K, Keys.J, Keys.L, AllContent._player2Texture);
            player1win = false;
            player2win = false;
            restartRec = new Rectangle((_graphics.PreferredBackBufferWidth / 2) - 100, (_graphics.PreferredBackBufferHeight / 2) - 50, 200, 100);
            winTextDimensions = new Point(400, 200);
            winTextRec = new Rectangle((_graphics.PreferredBackBufferWidth / 2) - (winTextDimensions.X / 2), (_graphics.PreferredBackBufferHeight / 4) - (winTextDimensions.Y), winTextDimensions.X, winTextDimensions.Y);

            _startMenu = new StartMenu(startRectangle, this, _settings);
            _returnToMainMenuRec = new Rectangle(_graphics.PreferredBackBufferWidth/2 - 100, _graphics.PreferredBackBufferHeight- 150, 200, 100);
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
            Rectangle mouseRectangle = new Rectangle(mouseState.X, mouseState.Y, 1, 1);

            if (mouseState.LeftButton == ButtonState.Pressed &&
                previousMouseState.LeftButton == ButtonState.Released)
            {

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
                    _creditsMusicPlaying = false;
                }
            }
            // COUNTDOWN
            else if (_startMenu.activeCountDown)
            {
                _startMenu.CountDown(deltaTime);
            }
            // WIN SCREENS
            else if(player1win || player2win)
            {
                if (mouseRectangle.Intersects(restartRec) && mouseState.LeftButton == ButtonState.Pressed &&
                previousMouseState.LeftButton == ButtonState.Released)
                {
                    Restart();
                }
                if (mouseRectangle.Intersects(_returnToMainMenuRec) && mouseState.LeftButton == ButtonState.Pressed &&
                previousMouseState.LeftButton == ButtonState.Released)
                {
                    Restart();
                    activeGame = false;
                    settingsMenu = false;
                    _creditsPlaying = false;
                    player1Score = 0;
                    player2Score = 0;
                    _startMenu.activeCountDown = false;

                }
            }
            // ACTUAL GAME
            else
            {
                _powerup_counter += deltaTime;

               

                if (_powerup_counter > _powerup_spawntime)
                {
                    _powerup_counter = 0;
                    _arena.SpawnPowerUp();
                }
                
                Bike tempPlayer1Pos = new Bike(_player1);
                
                bool player1moved = tempPlayer1Pos.Update(gameTime, Keyboard.GetState());
                if (player1moved)
                {
                    if (!(_arena.IsSafe(tempPlayer1Pos._position) && !tempPlayer1Pos.Collision(_arena.trailList)))
                    {
                        player2win = true;
                        player2Score++;
                    }
                    else
                    {
                        if (_arena.powerupList.Contains(tempPlayer1Pos._position))
                        {
                            tempPlayer1Pos._moveInterval = (float)(_settings.tickspeed * 0.5);
                            tempPlayer1Pos.powerUpTimer = 5;
                        }
                        SoundEffectInstance movesound = AllContent._moveSound.CreateInstance();
                        movesound.Volume = 0.1f;
                        movesound.Play();
                    }
                }


                Bike tempPlayer2Pos = new Bike(_player2);
                bool player2moved = tempPlayer2Pos.Update(gameTime, Keyboard.GetState());

                if (player2moved)
                {
                    if (!(_arena.IsSafe(tempPlayer2Pos._position) && !tempPlayer2Pos.Collision(_arena.trailList)))
                    {
                        player1win = true;
                        player1Score++;
                    }
                    else
                    {
                        if (_arena.powerupList.Contains(tempPlayer2Pos._position))
                        {
                            tempPlayer2Pos._moveInterval = (float)(_settings.tickspeed * 0.5);
                            tempPlayer2Pos.powerUpTimer = 5;
                        }
                        SoundEffectInstance movesound2 = AllContent._moveSound.CreateInstance();
                        movesound2.Volume = 0.1f;
                        movesound2.Play();
                    }
                }

                

                if (!player1win && !player2win)
                {
                    _arena.MarkTrail(_player1._position, CellType.Trail1);
                    _arena.MarkTrail(_player2._position, CellType.Trail2);
                }

                _player1.PlayerPositionUpdates(tempPlayer1Pos);
                _player2.PlayerPositionUpdates(tempPlayer2Pos);

                if (_player1.powerUpTimer > 0)
                {
                    _player1.powerUpTimer -= deltaTime;
                }
                else
                {
                    _player1._moveInterval = _settings.tickspeed;
                }

                if (_player2.powerUpTimer > 0)
                {
                    _player2.powerUpTimer -= deltaTime;
                }
                else
                {
                    _player2._moveInterval = _settings.tickspeed;
                }
            }

            previousMouseState = mouseState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            _spriteBatch.Begin();
            //SETTINGS DRAWRING
            if (settingsMenu)
            {
                _settings.Draw(_spriteBatch, _graphics, menuButtonRectangle);

            }
            //CREDITS DRAWRING
            else if (_creditsPlaying)
            {
                _credits.Draw(_spriteBatch, _graphics);
                _spriteBatch.Draw(AllContent._pressMain_Menu, _creditsRectangle, Color.White);
            }
            //MENU DRAWRING
            else if (!activeGame)
            {
                _startMenu.Draw(_spriteBatch, activeGame, _graphics, _creditsRectangle);
            }
            //tie drawring
            else if(player1win && player2win)
            {
                _spriteBatch.Draw(AllContent._backGround, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);
                _spriteBatch.Draw(AllContent._tieText, winTextRec, Color.White);
                _spriteBatch.Draw(AllContent._pressRestart, restartRec, Color.White);
                _spriteBatch.DrawString(
                    AllContent._font,
                    $"PLAYER 1 SCORE: " +
                    $"{player1Score}",
                    new Vector2(50, _graphics.PreferredBackBufferHeight / 2),
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
                _spriteBatch.DrawString(
                    AllContent._font,
                    $"PLAYER 2 SCORE: " +
                    $"{player2Score}",
                    new Vector2(_graphics.PreferredBackBufferWidth - 200, _graphics.PreferredBackBufferHeight / 2),
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
                _spriteBatch.Draw(AllContent._pressMain_Menu, _returnToMainMenuRec, Color.White);
            }
            //PLAYER 1 WIN SCREEN DRAWRING
            else if (player1win)
            {
                _spriteBatch.Draw(AllContent._backGround, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);
                _spriteBatch.Draw(AllContent._player1winsText, winTextRec, Color.White);
                _spriteBatch.Draw(AllContent._pressRestart, restartRec, Color.White);

                _spriteBatch.DrawString(
                    AllContent._font,
                    $"PLAYER 1 SCORE: " +
                    $"{player1Score}",
                    new Vector2(50, _graphics.PreferredBackBufferHeight / 2),
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
                _spriteBatch.DrawString(
                    AllContent._font,
                    $"PLAYER 2 SCORE: " +
                    $"{player2Score}",
                    new Vector2(_graphics.PreferredBackBufferWidth - 200, _graphics.PreferredBackBufferHeight / 2),
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
                _spriteBatch.Draw(AllContent._pressMain_Menu, _returnToMainMenuRec, Color.White);
            }
            //PLAYER 2 WIN SCREEN DRAWRING
            else if (player2win)
            {
                _spriteBatch.Draw(AllContent._backGround, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);
                _spriteBatch.Draw(AllContent._player2winsText, winTextRec, Color.White);
                _spriteBatch.Draw(AllContent._pressRestart, restartRec, Color.White);
                _spriteBatch.DrawString(
                    AllContent._font,
                    $"PLAYER 1 SCORE: " +
                    $"{player1Score}",
                    new Vector2(50, _graphics.PreferredBackBufferHeight / 2),
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
                _spriteBatch.DrawString(
                    AllContent._font,
                    $"PLAYER 2 SCORE: " +
                    $"{player2Score}",
                    new Vector2(_graphics.PreferredBackBufferWidth - 200, _graphics.PreferredBackBufferHeight / 2),
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
                _spriteBatch.Draw(AllContent._pressMain_Menu, _returnToMainMenuRec, Color.White);
            }
            //COUNTDOWN DRAWRING
            else if (!activeGame || _startMenu.activeCountDown)
            {
                _arena.Draw(_spriteBatch, AllContent._floor, AllContent._wall, AllContent._pressCredits, AllContent._pressCredits, AllContent._power_speed);
                _startMenu.Draw(_spriteBatch, activeGame, _graphics, _creditsRectangle);
                _player1.Draw(_spriteBatch, 20);
                _player2.Draw(_spriteBatch, 20);
            }
            //GAMEPLAY DRAWRING
            else
            {
                _arena.Draw(_spriteBatch, AllContent._floor, AllContent._wall, AllContent._player1Trail, AllContent._player2Trail, AllContent._power_speed);
                _player1.Draw(_spriteBatch, 20);
                _player2.Draw(_spriteBatch, 20);
            }
            

            _spriteBatch.End();

            base.Draw(gameTime);
        }

        public void Restart()
        {
            player1win = false;
            player2win = false;
            _player1 = new Bike(player1StartPos, Direction.Right, Color.White, Keys.W, Keys.S, Keys.A, Keys.D, AllContent._player1Texture);
            _player1._moveInterval = _settings.tickspeed;
            _player2 = new Bike(player2StartPos, Direction.Left, Color.White, Keys.I, Keys.K, Keys.J, Keys.L, AllContent._player2Texture);
            _player2._moveInterval = _settings.tickspeed;
            _arena = new Arena(40, 30);
            _startMenu.activeCountDown = true;
            _startMenu.countDown = 3;
            _startMenu._beepTimer = 3;
        }
    }
}