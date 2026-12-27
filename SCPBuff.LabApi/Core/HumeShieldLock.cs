using System;
using HarmonyLib;
using PlayerStatsSystem;

namespace SCPBuff.Core
{
    public static class HumeShieldLock
    {
        private const string Id = "scpbuff.humeshield";

        private static Harmony _harmony;

        public static void Install()
        {
            _harmony = new Harmony(Id);
            Patch("CurValue", nameof(CurrentPrefix));
            Patch("MaxValue", nameof(MaxPrefix));
        }

        public static void Uninstall()
        {
            _harmony?.UnpatchAll(Id);
            _harmony = null;
        }

        private static void Patch(string property, string prefix)
        {
            for (var type = typeof(HumeShieldStat); type != null; type = type.BaseType)
            {
                var setter = AccessTools.DeclaredPropertySetter(type, property);
                if (setter == null || setter.IsAbstract)
                    continue;

                _harmony.Patch(setter, prefix: new HarmonyMethod(AccessTools.Method(typeof(HumeShieldLock), prefix)));
                return;
            }

            throw new MissingMemberException(nameof(HumeShieldStat), property);
        }

        private static void CurrentPrefix(object __instance, ref float __0) =>
            BuffService.Current?.Shields.FilterCurrent(__instance, ref __0);

        private static void MaxPrefix(object __instance, ref float __0) =>
            BuffService.Current?.Shields.FilterMax(__instance, ref __0);
    }
}
