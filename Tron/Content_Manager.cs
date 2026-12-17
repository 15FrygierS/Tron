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
        public SoundEffect _moveSound;

        public Texture2D _settingsText;
        public Texture2D _settingsBox;
        public Texture2D _settingsBackground;

        public Texture2D _pressMain_Menu;
        public Texture2D _pressCredits;
        public Texture2D _wall;
        public Texture2D _floor;
        public Texture2D _power_gap;
        public Texture2D _power_speed;
        public Texture2D _credits_background;
        public SoundEffect _creditsMusic;
        public Texture2D _player1winsText;
        public Texture2D _player2winsText;
        public Texture2D _pressRestart;
        public Texture2D _player1Texture;
        public Texture2D _player2Texture;
        public Texture2D _tieText;
        public Texture2D _player1Trail;
        public Texture2D _player2Trail;
        public Texture2D _wasd;
        public Texture2D _ijkl;

        public Content_Manager(ContentManager Content)
        {
            _pressPlay = Content.Load<Texture2D>("Szymons_assets/press_play");
            _pressSettings = Content.Load<Texture2D>("Szymons_assets/settings");
            _font = Content.Load<SpriteFont>("Szymons_assets/Arial");

            _beep1 = Content.Load<SoundEffect>("Szymons_assets/beep");
            _beep2 = Content.Load<SoundEffect>("Szymons_assets/motorbike-start-hd");
            _moveSound = Content.Load<SoundEffect>("Szymons_assets/engine-ignition-click-volo-1-00-01");

            _TronLable = Content.Load<Texture2D>("Szymons_assets/TRON");
            _backGround = Content.Load<Texture2D>("Szymons_assets/background_2");

            _settingsText = Content.Load<Texture2D>("Szymons_assets/futeristic_settings");
            _font = Content.Load<SpriteFont>("Szymons_assets/Arial");

            _pressMain_Menu = Content.Load<Texture2D>("Szymons_assets/main_menu");
            _settingsText = Content.Load<Texture2D>("Szymons_assets/SETTINGS (1) (1)");
            _settingsBox = Content.Load<Texture2D>("Szymons_assets/new_settingsBox");
            _settingsBackground = Content.Load<Texture2D>("Szymons_assets/futeristic_settings");
            _pressCredits = Content.Load<Texture2D>("Szymons_assets/press_credits");

            _wall = Content.Load<Texture2D>("wall");
            _floor = Content.Load<Texture2D>("floor");
            _power_gap = Content.Load<Texture2D>("power_gap");
            _power_speed = Content.Load<Texture2D>("power_speed");

            _credits_background = Content.Load<Texture2D>("Szymons_assets/_creditsBackground");
            _creditsMusic = Content.Load<SoundEffect>("Szymons_assets/Adobe-Express-2022-05-18_-_Fire_Emblem_-_www.FesliyanStudios.com");

            _player1winsText = Content.Load<Texture2D>("Szymons_assets/Player 1 Wins-Photoroom");
            _player2winsText = Content.Load<Texture2D>("Szymons_assets/Player 2 Wins-Photoroom");
            _tieText = Content.Load<Texture2D>("Szymons_assets/Tie-Photoroom");
            _pressRestart = Content.Load<Texture2D>("Szymons_assets/press_restart");

            _player1Texture = Content.Load<Texture2D>("Szymons_assets/blue_character");
            _player2Texture = Content.Load<Texture2D>("Szymons_assets/orange_character");

            _player1Trail = Content.Load<Texture2D>("Szymons_assets/bluebox");
            _player2Trail = Content.Load<Texture2D>("Szymons_assets/orangebox");

            _wasd = Content.Load<Texture2D>("Szymons_assets/wasd_keys-Photoroom");
            _ijkl = Content.Load<Texture2D>("Szymons_assets/ijkl keys");



        }
    }
}
