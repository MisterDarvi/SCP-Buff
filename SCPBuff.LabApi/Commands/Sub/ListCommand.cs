using System.Collections.Generic;
using System.Linq;
using PlayerRoles;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public class ListCommand : ISubcommand
    {
        public IReadOnlyList<string> Names { get; } = new[] { "list", "roles", "rolehelp" };
        public string Usage => Lang.Get("usage_list");
        public int MinArguments => 0;

        public bool Execute(BuffService service, string[] args, out string response)
        {
            var lines = service.Config.RoleConfigs.Keys
                .Where(r => !r.IsProtected())
                .OrderBy(r => r.ToString())
                .Select(r => Format(service, r));

            response = Lang.Get("list_header") + "\n" + string.Join("\n", lines);
            return true;
        }

        public static string Format(BuffService service, RoleTypeId role)
        {
            var s = service.Resolve(role);
            return $"  [{(s.IsEnabled ? "+" : "-")}] {role}: HP {s.Health}, HS {s.HumeShield}{(s.IsGod ? ", GOD" : string.Empty)}";
        }
    }
}
