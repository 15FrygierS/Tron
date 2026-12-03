using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Threading;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.Xna.Framework.Content;

namespace Tron
{
    internal class StartMenu
    {
        public Texture2D _testTexture;
        public Rectangle _startRectangle;
        public SpriteFont _font;
        SoundEffect _beep1;
        SoundEffect _beep2;
        float _beepTimer;
        float countDown;
        public bool activeCountDown;
        Rectangle _settingsRectangle;
        public StartMenu(Rectangle _startRectangle)
        {
            this._startRectangle = _startRectangle;
            _beepTimer = 3f;
            countDown = 3;
            activeCountDown = false;
            _settingsRectangle = new Rectangle(0, 0, 100, 100);
        }
        public void LoadContent(ContentManager Content)
        {
            _testTexture = Content.Load<Texture2D>("small_red");
            _font = Content.Load<SpriteFont>("Arial");
            _beep1 = Content.Load<SoundEffect>("beep");
            _beep2 = Content.Load<SoundEffect>("MicrowaveBeep");
        }
        public void Draw(SpriteBatch _spriteBatch, bool gameActive)
        {
            if (gameActive == false)
            {
                _spriteBatch.Draw(_testTexture, _startRectangle, Color.White);
                _spriteBatch.DrawString(
                    _font,
                    $"start",
                    new Vector2(_startRectangle.X + 60, _startRectangle.Y + 75),
                    Color.Black,
                    0f,
                    Vector2.Zero,
                    2f,
                    SpriteEffects.None,
                    0f
                );
            }
            else
            {
                _spriteBatch.DrawString(
                    _font,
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

        public bool GameStarted(MouseState mouseState, MouseState previousMouseState)
        {
            bool valid = false;
            if (mouseState.LeftButton == ButtonState.Pressed &&
                    previousMouseState.LeftButton == ButtonState.Released)
            {
                Rectangle mouseRectanlge = new Rectangle(mouseState.X, mouseState.Y, 1, 1);
                if (mouseRectanlge.Intersects(_startRectangle))
                {
                    valid = true;
                    activeCountDown = true;
                }

                if
            }
            return valid;
        }

        public void CountDown(float deltaTime)
        {
            if (countDown <= _beepTimer)
            {
                if (_beepTimer > 0)
                {
                    _beep1.Play(0.1f, 1.0f, 1.0f);
                }
                else
                {
                    _beep2.Play(1.0f, 1.0f, 1.0f);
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
