using Microsoft.VisualBasic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Tron.Shared; // uses Shared.cs (Role C) for enums and other shared code

namespace Tron
{
    internal class Arena
    {
        private int _cellSize = 20;
        private CellType[,] _cells;
        private int _columns;
        private int _rows;
        private Random _random = new Random();
        public List<Point> trailList;
        public List<Point> powerupList;

        public Arena(int columns, int rows)
        {
            _columns = columns;
            _rows = rows;
            _cells = new CellType[columns, rows];
            trailList = new List<Point>();
            powerupList = new List<Point>();
            Reset();
        }
        public void Reset()
        {
            for (int x = 0; x < _columns; x++)
            {
                for (int y = 0; y < _rows; y++)
                {
                    _cells[x, y] = CellType.Empty;
                }
            }
        }
        public bool IsSafe(Point cell)
        {
            if (cell.X < 0 || cell.X >= _columns || cell.Y < 0 || cell.Y >= _rows )   
            {
                return false;
            }
            return true;
        }
        public void MarkTrail(Point cell, CellType owner)
        {
            _cells[cell.X, cell.Y] = owner;
            trailList.Add(cell);
        }

        public void SpawnPowerUp()
        {

            int x = _random.Next(0, _columns);
            int y = _random.Next(0, _rows);
            int count = 0;
            while (_cells[x, y] != CellType.Empty)
            {
                x = _random.Next(0, _columns);
                y = _random.Next(0, _rows);
                count++;
                if (count > _columns * _rows)
                {
                    break;
                }
            }
            _cells[x, y] = CellType.PowerUp;
            powerupList.Add(new Point(x, y));
        }
        public void Draw(SpriteBatch spriteBatch, Texture2D floorTexture, Texture2D wallTexture, Texture2D trailTexture1, Texture2D trailTexture2, Texture2D powerUpTexture)
        {
            for (int x = 0; x < _columns; x++)
            {
                for (int y = 0; y < _rows; y++)
                {
                    Texture2D textureToDraw = floorTexture;
                    if (_cells[x, y] == CellType.Empty)
                    {
                        textureToDraw = floorTexture;
                    }
                    else if (_cells[x, y] == CellType.Wall)
                    {
                        textureToDraw = wallTexture;
                    }
                    else if (_cells[x, y] == CellType.Trail1)
                    {
                        textureToDraw = trailTexture1;
                    }
                    else if (_cells[x, y] == CellType.Trail2)
                    {
                        textureToDraw = trailTexture2;
                    }
                    else if (_cells[x, y] == CellType.PowerUp)
                    {
                        textureToDraw = powerUpTexture;
                    }
                    spriteBatch.Draw(textureToDraw, new Rectangle(x * _cellSize, y * _cellSize, _cellSize, _cellSize), Color.White);
                }
            }
        }

    }
}