using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using static System.Net.Mime.MediaTypeNames;

namespace Tron
{
    internal class Settings
    {
        bool waitingForTickspeed;
        string userTickspeedInput;

        public float tickspeed;

        Rectangle tickSpeedRec;

        public Settings(GameWindow window, float tickSpeed)
        {
            window.TextInput += OnTextInput;

            tickspeed = tickSpeed;
            userTickspeedInput = tickspeed.ToString();

            waitingForTickspeed = false;

            tickSpeedRec = new Rectangle(200, 100, 100, 20);
        }

        public void Draw(SpriteBatch _spriteBatch, GraphicsDeviceManager _graphics, Rectangle menuButtonRec)
        {
            // Tick speed input
            
            _spriteBatch.Draw(Game1.AllContent._settingsBackground, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);

            _spriteBatch.Draw(Game1.AllContent._settingsBox, new Rectangle(tickSpeedRec.X - 40, tickSpeedRec.Y - 25, 170, 50), Color.White);
            _spriteBatch.Draw(Game1.AllContent._settingsText, new Rectangle((int)((_graphics.PreferredBackBufferWidth / 2) - 100), -20, 200, 100),Color.White);
            _spriteBatch.DrawString(
                    Game1.AllContent._font,
                    $"Tick Speed:",
                    new Vector2(tickSpeedRec.X, tickSpeedRec.Y - 20),
                    Color.White,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
            _spriteBatch.DrawString(
                    Game1.AllContent._font,
                    $"Click and type to edit, enter or click anywhere else to stop",
                    new Vector2(tickSpeedRec.X, tickSpeedRec.Y - 50),
                    Color.White,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
            _spriteBatch.DrawString(Game1.AllContent._font, userTickspeedInput, new Vector2(tickSpeedRec.X, tickSpeedRec.Y), Color.White);

            _spriteBatch.Draw(Game1.AllContent._pressMain_Menu, menuButtonRec, Color.White);
            
        }

        public void settingsLogic(MouseState mouseState,MouseState previousMouseState,KeyboardState keyboardState)
        {
            if (mouseState.LeftButton == ButtonState.Pressed && previousMouseState.LeftButton == ButtonState.Released)
            {
                Rectangle mouseRectangle = new Rectangle(mouseState.X,mouseState.Y,1,1);

                if (mouseRectangle.Intersects(tickSpeedRec))
                    waitingForTickspeed = true;
                else
                    waitingForTickspeed = false;
            }

            if (waitingForTickspeed && keyboardState.IsKeyDown(Keys.Enter))
            {
                waitingForTickspeed = false;
            }
        }

        private void OnTextInput(object sender, TextInputEventArgs args)
        {
            if (waitingForTickspeed)
            {
                char input = args.Character;

                if (char.IsDigit(input) && userTickspeedInput.Length < 6)
                    userTickspeedInput += input;
                else if (input == '.' && !userTickspeedInput.Contains("."))
                    userTickspeedInput += input;
                else if (input == '\b' && userTickspeedInput.Length > 0)
                    userTickspeedInput = userTickspeedInput.Remove(userTickspeedInput.Length -1);

                tickspeed = float.TryParse(userTickspeedInput,out float speed) ? speed : 0.4f;
            }
        }
    }
}