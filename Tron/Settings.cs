using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Threading;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;
using Microsoft.Xna.Framework.Content;

namespace Tron
{
    internal class Settings
    {
        bool waitingForTickspeed;
        string userTickspeedInput;
        float tickspeedInput;

        public Settings()
        {
            waitingForTickspeed = false;
        }

        public void settingsLogic()
        {

        }
    }
}
