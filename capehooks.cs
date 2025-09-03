
using System;
using System.Linq;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using UnityEngine;

namespace CapeSinglePlayer
{
    public partial class CapePlugin
    {
        // capes
        private void CapeHooks()
        {
            On.PlayerGraphics.Update += PlayerGraphics_UpdateCosmetics;
            On.PlayerGraphics.Reset += PlayerGraphics_ResetCosmetics;
            On.PlayerGraphics.DrawSprites += PlayerGraphics_DrawSpritesCosmetics;
            On.PlayerGraphics.AddToContainer += PlayerGraphics_AddToContainerCosmetics;
            IL.PlayerGraphics.InitiateSprites += PlayerGraphics_InitiateSpritesCosmetics;
        }

        void PlayerGraphics_InitiateSpritesCosmetics(ILContext cursor) {
            try {
                ILCursor c = new(cursor);

                // inserted right after 
                // num += this.mudSpriteCount;
                int numofsprites_loc = default;

                
                c.GotoNext(
                    MoveType.After,
                    x => x.MatchLdloc(0),
                    x => x.MatchLdarg(0),
                    x => x.MatchLdfld(out _), // mudsprite
                    x => x.MatchAdd(),
                    x => x.MatchStloc(out numofsprites_loc)
                );

                c.Emit(OpCodes.Ldarg_0);
                c.Emit(OpCodes.Ldloca, numofsprites_loc);
                c.EmitDelegate((PlayerGraphics self, ref int numofsprites) => {
                    try {
                        Logger.LogDebug(self);
                        Logger.LogDebug(numofsprites);
                        if (UseBuiltInCapes)
                        {
                            if (!SlugcatCape.cloaked_slugcats.TryGetValue(self, out var cape))
                            {
                                Color? cape_color = SlugcatCape.getCapeColor();
                                if (cape_color.HasValue)
                                {
                                    cape = new SlugcatCape(self, numofsprites - SlugcatCape.totalSprites, cape_color.Value);
                                }
                            }

                            if (cape is not null)
                            {
                                numofsprites += SlugcatCape.totalSprites;
                                cape.firstSpriteIndex = numofsprites - SlugcatCape.totalSprites;
                            }

                        }
                    } catch (Exception except) {
                        Logger.LogError(except);
                    }
                });

                c.GotoNext(
                    MoveType.After,
                    x => x.MatchLdarg(1),
                    x => x.MatchLdloc(0),
                    x => x.MatchNewarr<FSprite>(),
                    x => x.MatchStfld<RoomCamera.SpriteLeaser>(nameof(RoomCamera.SpriteLeaser.sprites))
                );


                c.Emit(OpCodes.Ldarg_0);
                c.Emit(OpCodes.Ldarg_1);
                c.Emit(OpCodes.Ldarg_2);
                c.EmitDelegate((PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, RoomCamera rCam) => {
                    try {
                        if (UseBuiltInCapes) {
                            if (SlugcatCape.cloaked_slugcats.TryGetValue(self, out var cape)) {
                                cape.InitiateSprites(sLeaser, rCam);
                            }
                        }
                    } catch (Exception except) {
                        Logger.LogError(except);
                    }
                });

            } catch(Exception except) {
                Logger.LogError(except); 
            }
        }

        void PlayerGraphics_UpdateCosmetics(On.PlayerGraphics.orig_Update orig, PlayerGraphics self) {
            orig(self);
            try {                
                if (UseBuiltInCapes)
                {
                    if (SlugcatCape.cloaked_slugcats.TryGetValue(self, out var cape))
                    {
                        cape.Update();
                    }
                }
            } catch (Exception except) {
                Logger.LogError(except);
            }
        }

        void PlayerGraphics_ResetCosmetics(On.PlayerGraphics.orig_Reset orig, PlayerGraphics self) {
            orig(self);
            try {                
                if (UseBuiltInCapes) {
                    if (SlugcatCape.cloaked_slugcats.TryGetValue(self, out var cape)) {
                        cape.Reset();
                    }
                }
            } catch (Exception except) {
                Logger.LogError(except);
            }
        }

        void PlayerGraphics_DrawSpritesCosmetics(On.PlayerGraphics.orig_DrawSprites orig, 
                PlayerGraphics self, RoomCamera.SpriteLeaser sLeaser, 
                RoomCamera rCam, float timeStacker, Vector2 camPos) {  
            orig(self, sLeaser, rCam, timeStacker, camPos);

            try {
                if (UseBuiltInCapes) {
                    if (SlugcatCape.cloaked_slugcats.TryGetValue(self, out var cape))
                    {
                        cape.DrawSprites(sLeaser, rCam, timeStacker, camPos);
                    }
                }
            } catch (Exception except) {
                Logger.LogError(except);
            }
        }

        public void PlayerGraphics_AddToContainerCosmetics(On.PlayerGraphics.orig_AddToContainer orig, global::PlayerGraphics self, global::RoomCamera.SpriteLeaser sLeaser, global::RoomCamera rCam, global::FContainer newContatiner) {  
            orig(self, sLeaser, rCam, newContatiner);

            try {
                if (UseBuiltInCapes) {
                    if (SlugcatCape.cloaked_slugcats.TryGetValue(self, out var cape)) {
                        cape.AddToContainer(sLeaser, rCam, newContatiner);
                    }
                }
            } catch (Exception except) {
                Logger.LogError(except);
            }
        }

    }
}
