using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using PlayerRoles;
using SCPBuff.Config;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Storage
{
    public static class LegacyImporter
    {
        public static void Run(OverrideStore store, IBuffConfig config, string disabledFile, string godFile, string statsFile, Action<string> log)
        {
            if (File.Exists(store.FilePath))
                return;

            try
            {
                bool imported = false;

                foreach (var (role, p) in Read(disabledFile))
                {
                    if (p[1] == "1") { store.Edit(role).Enabled = false; imported = true; }
                }

                foreach (var (role, p) in Read(godFile))
                {
                    if (p[1] == "1") { store.Edit(role).God = true; imported = true; }
                }

                foreach (var (role, p) in Read(statsFile))
                {
                    if (p.Length < 3 || !config.RoleConfigs.TryGetValue(role, out var cfg))
                        continue;

                    if (TryNumber(p[1], out var hp) && hp > 0 && hp != cfg.Health) { store.Edit(role).Health = hp; imported = true; }
                    if (TryNumber(p[2], out var hs) && hs > 0 && hs != cfg.HumeShield) { store.Edit(role).HumeShield = hs; imported = true; }
                }

                if (!imported)
                    return;

                store.Save();
                log(Lang.Get("imported"));
            }
            catch (Exception e)
            {
                log(Lang.Get("import_failed", e.Message));
            }
        }

        private static IEnumerable<(RoleTypeId, string[])> Read(string path)
        {
            if (!File.Exists(path))
                yield break;

            foreach (var line in File.ReadAllLines(path))
            {
                var parts = line.Split('=');
                if (parts.Length >= 2 && Enum.TryParse(parts[0], out RoleTypeId role) && !role.IsProtected())
                    yield return (role, parts);
            }
        }

        private static bool TryNumber(string s, out float value) =>
            float.TryParse(s.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value);
    }
}
