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
        private Direction _direction;
        public Direction _tempDirection; // needed to prevent the character from going back on their own trail
        private Microsoft.Xna.Framework.Color _colour;
        private Keys _upKey, _downKey, _leftKey, _rightKey;
        private float _moveTimer;
        public float _moveInterval;
        private bool _isAlive;
        private Texture2D _sheet;
        private Texture2D _trail;
        private Texture2D _bikeTexture;
        public float powerUpTimer;

        public Bike(Point start, Direction startDirection, Microsoft.Xna.Framework.Color colour, Keys up, Keys down, Keys left, Keys right, Texture2D bikeTexture)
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
            _bikeTexture = bikeTexture;
            _tempDirection = startDirection;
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
            powerUpTimer = player.powerUpTimer;
            _tempDirection = player._tempDirection;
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
            powerUpTimer = tempPosition.powerUpTimer;
            _tempDirection = tempPosition._tempDirection;
        }

        public bool Update(GameTime gameTime, KeyboardState keys)
        {
            bool moved = false;
            if (keys.IsKeyDown(_downKey))
                _tempDirection = Direction.Down;
            else if (keys.IsKeyDown(_upKey))
                _tempDirection = Direction.Up;
            else if (keys.IsKeyDown(_leftKey))
                _tempDirection = Direction.Left;
            else if (keys.IsKeyDown(_rightKey))
                _tempDirection = Direction.Right;

            float deltatime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            _moveTimer += deltatime;
            if (_moveTimer >= _moveInterval)
            {
                _moveTimer -= _moveInterval;
                Vector2 bike = _position.ToVector2();

                if (_tempDirection == Direction.Up && _direction != Direction.Down)   // These will likely need to be changed to properly adjust the direction.
                    _direction = _tempDirection;
                else if (_tempDirection == Direction.Down && _direction != Direction.Up)
                    _direction = _tempDirection;
                else if (_tempDirection == Direction.Left && _direction != Direction.Right)
                    _direction = _tempDirection;
                else if (_tempDirection == Direction.Right && _direction != Direction.Left)
                    _direction = _tempDirection;

                if (_direction == Direction.Up)
                    bike.Y--;
                else if (_direction == Direction.Down)
                    bike.Y++;
                else if (_direction == Direction.Left)
                    bike.X--;
                else
                    bike.X++;


                moved = true;
                _position = bike.ToPoint();
                
            }
            return moved;
        }

        public void Draw(SpriteBatch spriteBatch, int cellSize)
        {
            //Rectangle source = new Rectangle(cellSize * cellSize, 0, cellSize, cellSize);
            //spriteBatch.Draw(_bikeTexture, _position.ToVector2() * cellSize, source, _colour);

            spriteBatch.Draw(_bikeTexture, new Rectangle(_position.X * cellSize, _position.Y * cellSize, cellSize, cellSize), _colour);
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
   

