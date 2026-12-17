using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Tron
{
    internal class StartMenu
    {
        Rectangle _startRectangle;
        public float _beepTimer;
        public float countDown;
        public bool activeCountDown;
        Game1 game;
        Settings settings;
        public StartMenu(Rectangle startRectangle, Game1 _game, Settings _settings)
        {
            _startRectangle = startRectangle;

            _beepTimer = 3f;
            countDown = 3f;
            game = _game;
            settings = _settings;

            activeCountDown = false;
        }

        public void Draw(SpriteBatch _spriteBatch, bool gameActive, GraphicsDeviceManager _graphics, Rectangle _creditsRectangle)
        {
            if (activeCountDown == false)
            {
                _spriteBatch.Draw(Game1.AllContent._backGround, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);
                _spriteBatch.Draw(Game1.AllContent._TronLable, new Rectangle((_graphics.PreferredBackBufferWidth / 2 - 200), 50, 400, 150), Color.White);
            }

            if (gameActive == false)
            {
                _spriteBatch.Draw(Game1.AllContent._pressPlay, _startRectangle, Color.White);
                _spriteBatch.Draw(Game1.AllContent._pressCredits, _creditsRectangle, Color.White);

                _spriteBatch.Draw(Game1.AllContent._pressSettings, new Rectangle(10, 10, 100, 50), Color.White);
                _spriteBatch.Draw(Game1.AllContent._wasd, new Rectangle(100, (_graphics.PreferredBackBufferWidth / 2) - 100 , 300, 300), Color.White);
                _spriteBatch.Draw(Game1.AllContent._ijkl, new Rectangle(400, (_graphics.PreferredBackBufferWidth / 2) -30, 250, 170), Color.White);
            }
            else
            {
                _spriteBatch.DrawString(
                    Game1.AllContent._font,
                    $"{Math.Round(countDown, 2)}",
                    new Vector2(350, 50),
                    Color.Red,
                    0f,
                    Vector2.Zero,
                    2f,
                    SpriteEffects.None,
                    0f
                );
            }
        }

        public bool GameStarted(
            MouseState mouseState,
            MouseState previousMouseState)
        {
            if (mouseState.LeftButton == ButtonState.Pressed &&
                previousMouseState.LeftButton == ButtonState.Released)
            {
                Rectangle mouseRectangle = new Rectangle(mouseState.X,mouseState.Y, 1, 1);

                if (mouseRectangle.Intersects(_startRectangle))
                {
                    activeCountDown = true;
                    game._player1._moveInterval = settings.tickspeed;
                    game._player2._moveInterval = settings.tickspeed;
                    
                    return true;
                }
            }

            return false;
        }

        public void CountDown(float deltaTime)
        {
            if (countDown <= _beepTimer)
            {
                if (_beepTimer > 0)
                {
                    Game1.AllContent._beep1.Play(0.1f, 1f, 1f);
                }
                else
                {
                    Game1.AllContent._beep2.Play(1f, 1f, 1f);
                }

                _beepTimer -= 1;
            }

            if (countDown < 0)
            {
                activeCountDown = false;
            }

            countDown -= deltaTime;
        }
    }
}