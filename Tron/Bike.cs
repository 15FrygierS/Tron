using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static Tron.Shared;
using Point = Microsoft.Xna.Framework.Point;
using Rectangle = Microsoft.Xna.Framework.Rectangle;

namespace Tron
{
    public class Bike
    {
        public Point _position;
        private Direction _direction; // Direction will function once the shared enum is implemented. Currently it won't work as intended due to the lack of the enums being set.
        private Microsoft.Xna.Framework.Color _colour;
        private Keys _upKey, _downKey, _leftKey, _rightKey;
        private float _moveTimer;
        public float _moveInterval;
        private bool _isAlive;
        private Texture2D _sheet;
        private Texture2D _trail;

        public Bike(Point start, Direction startDirection, Microsoft.Xna.Framework.Color colour, Keys up, Keys down, Keys left, Keys right)
        {
            _position = start;
            _direction = startDirection;
            _colour = colour;
            _upKey = up;
            _downKey = down;
            _leftKey = left;
            _rightKey = right;
            _moveTimer = 0f;
            _isAlive = true;
        }

        public Bike(Bike player)
        {
            _position = player._position;
            _direction = player._direction;
            _upKey = player._upKey;
            _downKey = player._downKey;
            _leftKey = player._leftKey;
            _rightKey = player._rightKey;
            _moveTimer = player._moveTimer;
            _moveInterval = player._moveInterval;
        }
        public void PlayerPositionUpdates(Bike tempPosition)
        {
            _position = tempPosition._position;
            _direction = tempPosition._direction;
            _upKey = tempPosition._upKey;
            _downKey = tempPosition._downKey;
            _leftKey = tempPosition._leftKey;
            _rightKey = tempPosition._rightKey;
            _moveTimer = tempPosition._moveTimer;
            _moveInterval = tempPosition._moveInterval;
        }

        public bool Update(GameTime gameTime, KeyboardState keys)
        {
            bool moved = false;
            if (keys.IsKeyDown(_downKey))
                _direction = Direction.Down;
            else if (keys.IsKeyDown(_upKey))
                _direction = Direction.Up;
            else if (keys.IsKeyDown(_leftKey))
                _direction = Direction.Left;
            else if (keys.IsKeyDown(_rightKey))
                _direction = Direction.Right;

            float deltatime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _moveTimer += deltatime;
            if (_moveTimer >= _moveInterval)
            {
                _moveTimer -= _moveInterval;
                Vector2 bike = _position.ToVector2();

                if (_direction == Direction.Up)   // These will likely need to be changed to properly adjust the direction.
                    bike.Y -= 1;
                else if (_direction == Direction.Down)
                    bike.Y += 1;
                else if (_direction == Direction.Left)
                    bike.X -= 1;
                else if (_direction == Direction.Right)
                    bike.X += 1;
                moved = true;
                _position = bike.ToPoint();
                
            }
            return moved;
        }

        public void Draw(SpriteBatch spriteBatch, int cellSize)
        {
            Rectangle source = new Rectangle(cellSize * cellSize, 0, cellSize, cellSize);
            spriteBatch.Draw(Game1.AllContent._pressPlay, _position.ToVector2() * cellSize, source, _colour);
        }
        public Point Position { get { return _position; } }

        public bool Collision(List<Point> trail)
        {

             if (trail.Contains(_position))
                {
                    _isAlive = false;
                    return true;
                }

            return false;
        }

        public void Reset(Point startPosition, Direction startDirection)
        {
            _position = startPosition;
            _direction = startDirection;
            _isAlive = true;
        }  
    }

} // Not completely done, and definitely requires plenty of fixing.
   

