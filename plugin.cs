
using System;
using System.Linq;
using BepInEx;

namespace CapeSinglePlayer
{

    [BepInPlugin("invalidunits.capes", "Capes", "0.1")]
    public partial class CapePlugin : BaseUnityPlugin
    {

        static bool IsInit = false;
        static bool meadowEnabled = false;
        public static CapeOptionsMenu optionsMenu;

        private void Awake()
        {
            On.RainWorld.PostModsInit += RainWorld_PostModsInit;
        }


        void RainWorld_PostModsInit(On.RainWorld.orig_PostModsInit orig, RainWorld self)
        {
            orig(self);
        }

        public bool UseBuiltInCapes => !IsOnline;
    }
}
