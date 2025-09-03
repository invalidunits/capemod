
using System;
using UnityEngine;
using BepInEx;
using MonoMod.RuntimeDetour;
using RainMeadow;
using System.Linq;

namespace CapeSinglePlayer
{

    public partial class CapePlugin : BaseUnityPlugin
    {

        public static bool IsOnline => meadowEnabled ? InMeadowLobbyImpl() : false;

        private static bool InMeadowLobbyImpl()
        {
            return OnlineManager.lobby != null;
        }

        public void MeadowHooks()
        {
            new Hook(typeof(OnlineGameMode).GetMethod(nameof(OnlineGameMode.AddClientData)), OnlineGameMode_AddClientData);
            new Hook(typeof(RainMeadow.RainMeadow).Assembly.DefinedTypes.First(x => x.Name == "CapeManager").GetMethods().Where(x => x.Name == "HasCape").First(), CapeManager_HasCape);
        }

        public Color? CapeManager_HasCape(Func<MeadowPlayerId, Color?> orig, MeadowPlayerId id)
        {
            try
            {
                if (OnlineManager.mePlayer.id == id)
                {
                    return CapeSinglePlayer.SlugcatCape.getCapeColor();
                }

                var player = OnlineManager.players.Where(x => x.id == id).FirstOrDefault();
                if (player is not null && OnlineManager.lobby.clientSettings.TryGetValue(player, out var clientSettings))
                {
                    if (clientSettings.TryGetData<CustomCapeData>(out var capeData))
                    {
                        return capeData.color;
                    }
                }
            }
            catch (Exception except)
            {
                Logger.LogError(except);
            }
            
            return orig(id);
        }


        public void OnlineGameMode_AddClientData(Action<OnlineGameMode> orig, OnlineGameMode self)
        {
            orig(self);
            try
            {
                var color = SlugcatCape.getCapeColor();
                if (color.HasValue)
                {
                    self.clientSettings.AddData(new CustomCapeData(color.Value));
                }
            }
            catch (Exception except)
            {
                Logger.LogError(except);
            }

        }


        public class CustomCapeData : OnlineEntity.EntityData
        {
            public CustomCapeData() {}
            public CustomCapeData(Color color) { this.color = color; }
            public Color color = Color.red;
            public class CustomCapeState : OnlineEntity.EntityData.EntityDataState
            {
                [OnlineFieldColorRgb]
                public Color color;
                public CustomCapeState() { }

                public CustomCapeState(CustomCapeData data)
                {
                    color = data.color;
                }

                public override void ReadTo(OnlineEntity.EntityData data, OnlineEntity onlineEntity)
                {
                    if (data is CustomCapeData capeData)
                    {
                        capeData.color = color;
                    }
                }

                public override Type GetDataType() => typeof(CustomCapeData);
            }

            public override EntityDataState MakeState(OnlineEntity entity, OnlineResource inResource)
            {
                return new CustomCapeState(this);
            }
        }
    }
}
