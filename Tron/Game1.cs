using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

/* 
*  20px cell size; 40x30 cells in arena; 800x600 window size
*/

namespace Tron
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        private Arena arena = new Arena(40,30);
        private Texture2D floorTexture;
        private Texture2D wallTexture;
        private Texture2D trailTexture1;
        private Texture2D trailTexture2;
        private Texture2D powerUpTexture;
        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            floorTexture = Content.Load<Texture2D>("floor");
            wallTexture = Content.Load<Texture2D>("wall");
            //trailTexture1 = Content.Load<Texture2D>("");
            //trailTexture2 = Content.Load<Texture2D>("");
            powerUpTexture = Content.Load<Texture2D>("power_speed");

            // TODO: use this.Content to load your game content here - -
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);
            _spriteBatch.Begin();
            
            
            arena.Draw(_spriteBatch, floorTexture, wallTexture, null, null, powerUpTexture); //missing trail textures


            _spriteBatch.End();
            base.Draw(gameTime);
        }
    }
}
