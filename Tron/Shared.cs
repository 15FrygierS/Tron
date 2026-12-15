using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
using System.Net.Mime;
using Microsoft.Xna.Framework.Content;

namespace Tron
{
    public class Shared
    {
        public enum Direction { Up, Down, Left, Right }
        public enum CellType { Empty, Wall, Trail1, Trail2, PowerUp }
        public enum GameState { Title, Countdown, Playing, RoundOver, MatchOver }

        public void LoadContent(ContentManager content) { }
        public void Update(GameTime gameTime) { }
        public void Draw(SpriteBatch spriteBatch) { }

    }
}
