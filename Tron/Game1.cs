using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Threading;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;

namespace Tron
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        SpriteFont _font;
        bool activeGame;
        MouseState previousMouseState;
        bool settingsMenu;
        

        StartMenu _startMenu;


        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            

            IsMouseVisible = true;
            activeGame = false;
            settingsMenu = false;

            Vector2 _startRectangleDimensions = new Vector2(200, 200);
            _startMenu = new StartMenu(new Rectangle((int)((_graphics.PreferredBackBufferWidth / 2) - (_startRectangleDimensions.X / 2)), (int)((_graphics.PreferredBackBufferHeight / 2) - (_startRectangleDimensions.Y / 2)), (int)_startRectangleDimensions.X, (int)_startRectangleDimensions.Y));

            Window.TextInput += (sender, args) =>
            {
                if (waitingForTickspeed)
                {
                    userTickspeedInput += args.Character;
                }
            };

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            _startMenu.LoadContent(Content);

            _font = Content.Load<SpriteFont>("Arial");

            // TODO: use this.Content to load your game content here - -
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            float deltaTime = (float)gameTime.ElapsedGameTime.TotalSeconds;
            MouseState mouseState = Mouse.GetState();

            if (activeGame == false)
            {
                activeGame = _startMenu.GameStarted(mouseState, previousMouseState);
            }
            else if (_startMenu.activeCountDown)
            {
                _startMenu.CountDown(deltaTime);
            }

            // TODO: Add your update logic here
            previousMouseState = mouseState;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            if(activeGame == false || _startMenu.activeCountDown)
            {
                _startMenu.Draw(_spriteBatch, activeGame);
            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
