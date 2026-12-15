using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace Tron
{
    internal class Credits
    {
        public Vector2 startPosition;
        public Credits()
        {

        }

        public void Draw(SpriteBatch _spriteBatch, GraphicsDeviceManager _graphics)
        {
            _spriteBatch.Draw(Game1.AllContent._credits_background, new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight), Color.White);
            _spriteBatch.DrawString(
                    Game1.AllContent._font,
                    $"Programmers",
                    new Vector2(startPosition.X - 50, startPosition.Y),
                    Color.White,
                    0f,
                    Vector2.Zero,
                    1.5f,
                    SpriteEffects.None,
                    0f
                );
            _spriteBatch.DrawString(
                    Game1.AllContent._font,
                    $"Artem",
                    new Vector2(startPosition.X, startPosition.Y- 50),
                    Color.White,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
            _spriteBatch.DrawString(
                    Game1.AllContent._font,
                    $"Szymon",
                    new Vector2(startPosition.X, startPosition.Y- 100),
                    Color.White,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
            _spriteBatch.DrawString(
                    Game1.AllContent._font,
                    $"Jaykub",
                    new Vector2(startPosition.X, startPosition.Y- 150),
                    Color.White,
                    0f,
                    Vector2.Zero,
                    0.7f,
                    SpriteEffects.None,
                    0f
                );
            startPosition.Y++;

        }
    }
}
