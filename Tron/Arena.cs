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

namespace Tron
{
    internal class Arena
    {
        private CellType[,] _cells;
        private int _columns;
        private int _rows;
        private Random _random = new Random();
        
        public Arena(int columns, int rows)
        {
            _columns = columns;
            _rows = rows;
            _cells = new CellType[columns, rows];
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
            bool safe = true;
            if (cell.X < 0 || cell.X >= _columns || cell.Y < 0 || cell.Y >= _rows || _cells[cell.X, cell.Y] != CellType.Empty)
            {
                safe = false;
            }
            return safe;
        }
        public void MarkTrail(Point cell, CellType owner)
        {
            _cells[cell.X, cell.Y] = owner;
        }


    }
}
