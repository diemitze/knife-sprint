using Comfort.Common;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace KnifeSprint.Patches
{
    public class ApplyMotionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MovementState), nameof(MovementState.ApplyMotion));
        }

        [PatchPrefix]
        private static void Prefix(MovementState __instance, ref Vector3 motion)
        {
            var context = __instance.MovementContext;
            if (!context.IsSprintEnabled) return;

            var gameWorld = Singleton<GameWorld>.Instance;
            if (gameWorld == null || gameWorld.MainPlayer == null) return;

            var player = context._player;
            if (player != gameWorld.MainPlayer) return;

            var hc = player.HandsController;
            if (hc == null || hc.TryCast<Player.BaseKnifeController>() == null) return;

            motion *= Plugin.SpeedMultiplier.Value;
        }
    }
}
