using System;
using System.Collections.Generic;
using System.Linq;
using BepInEx;
using BepInEx.Logging;
using Menu.Remix.MixedUI;
using UnityEngine;

namespace CapeSinglePlayer 
{
    public class CapeOptionsMenu : OptionInterface
    {

        public Configurable<Color> capeColor;
        public CapeOptionsMenu() : base()
        {
            capeColor = this.config.Bind<Color>("capeColor", Color.red);
        }

        public override void Initialize()
        {
            base.Initialize();
        
            var GeneralTab = new OpTab(this, "General");
            GeneralTab.AddItems(
                new OpColorPicker(capeColor, new Vector2(0f, 400f))
            ); 
            
            this.Tabs = new OpTab[] {
                GeneralTab
            };
        }
    }
}
