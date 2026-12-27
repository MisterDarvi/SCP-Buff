using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using PlayerRoles;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands
{
    public static class ArgumentParser
    {
        private static readonly Dictionary<string, RoleTypeId> Roles = BuildRoles();

        public static bool TryRole(string input, out RoleTypeId role) => Roles.TryGetValue(Normalize(input), out role);

        public static bool TryRoles(string input, BuffService service, out List<RoleTypeId> roles, out string error)
        {
            error = null;
            if (input.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                roles = service.Config.RoleConfigs.Keys.Where(r => !r.IsProtected()).ToList();
                return true;
            }

            roles = new List<RoleTypeId>();
            foreach (var part in input.Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!TryRole(part, out var role))
                    error = Lang.Get("unknown_role", part);
                else if (role.IsProtected())
                    error = Lang.Get("protected_role", role);
                else
                    roles.Add(role);

                if (error != null)
                    return false;
            }

            if (roles.Count == 0)
                error = Lang.Get("no_role");
            return error == null;
        }

        public static bool TryValue(string input, out float value) =>
            float.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            && value >= 0 && value <= 1000000;

        public static bool TrySwitch(string input, out bool value)
        {
            switch (input.ToLowerInvariant())
            {
                case "true": case "1": case "on": case "yes": value = true; return true;
                case "false": case "0": case "off": case "no": value = false; return true;
                default: value = false; return false;
            }
        }

        private static string Normalize(string s) =>
            s.ToLowerInvariant().Replace(" ", string.Empty).Replace("-", string.Empty).Replace("_", string.Empty);

        private static Dictionary<string, RoleTypeId> BuildRoles()
        {
            var map = new Dictionary<string, RoleTypeId>();
            foreach (RoleTypeId role in Enum.GetValues(typeof(RoleTypeId)))
            {
                var name = Normalize(role.ToString());
                map[name] = role;
                if (name.StartsWith("scp"))
                    map[name.Substring(3)] = role;
            }

            void Alias(RoleTypeId role, params string[] names)
            {
                foreach (var n in names)
                    map[n] = role;
            }

            Alias(RoleTypeId.Scp0492, "zombie");
            Alias(RoleTypeId.ClassD, "dclass", "dboy");
            Alias(RoleTypeId.Scientist, "sci");
            Alias(RoleTypeId.FacilityGuard, "guard");
            Alias(RoleTypeId.NtfPrivate, "private");
            Alias(RoleTypeId.NtfSergeant, "sergeant");
            Alias(RoleTypeId.NtfSpecialist, "specialist");
            Alias(RoleTypeId.NtfCaptain, "captain");
            Alias(RoleTypeId.ChaosConscript, "conscript");
            Alias(RoleTypeId.ChaosRepressor, "repressor");
            Alias(RoleTypeId.ChaosMarauder, "marauder");
            Alias(RoleTypeId.ChaosRifleman, "rifleman");
            Alias(RoleTypeId.Tutorial, "tut");
            Alias(RoleTypeId.Spectator, "spec");
            return map;
        }
    }
}
