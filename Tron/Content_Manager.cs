using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tron
{
    public class Content_Manager
    {
        public Texture2D _pressPlay;
        public Texture2D _pressSettings;
        public Texture2D _TronLable;
        public Texture2D _backGround;

        public SpriteFont _font;

        public SoundEffect _beep1;
        public SoundEffect _beep2;

        public Texture2D _settingsText;
        public Texture2D _settingsBox;
        public Texture2D _settingsBackground;

        public Texture2D _pressMain_Menu;

        public Content_Manager(ContentManager Content)
        {
            _pressPlay = Content.Load<Texture2D>("Szymons_assets/press_play");
            _pressSettings = Content.Load<Texture2D>("Szymons_assets/settings");
            _font = Content.Load<SpriteFont>("Szymons_assets/Arial");

            _beep1 = Content.Load<SoundEffect>("Szymons_assets/beep");
            _beep2 = Content.Load<SoundEffect>("Szymons_assets/MicrowaveBeep");

            _TronLable = Content.Load<Texture2D>("Szymons_assets/TRON");
            _backGround = Content.Load<Texture2D>("Szymons_assets/background_2");

            _settingsText = Content.Load<Texture2D>("Szymons_assets/futeristic_settings");
            _font = Content.Load<SpriteFont>("Szymons_assets/Arial");

            _pressMain_Menu = Content.Load<Texture2D>("Szymons_assets/main_menu");
            _settingsText = Content.Load<Texture2D>("Szymons_assets/SETTINGS (1) (1)");
            _settingsBox = Content.Load<Texture2D>("Szymons_assets/new_settingsBox");
            _settingsBackground = Content.Load<Texture2D>("Szymons_assets/futeristic_settings");
        }
    }
}
