using System.Collections.Generic;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public class GodCommand : ISubcommand
    {
        public IReadOnlyList<string> Names { get; } = new[] { "god" };
        public string Usage => Lang.Get("usage_god");
        public int MinArguments => 2;

        public bool Execute(BuffService service, string[] args, out string response)
        {
            if (!ArgumentParser.TryRoles(args[0], service, out var roles, out response))
                return false;

            if (!ArgumentParser.TrySwitch(args[1], out var enabled))
            {
                response = Lang.Get("on_or_off");
                return false;
            }

            service.SetGod(roles, enabled);
            response = Lang.Get(enabled ? "god_on" : "god_off", string.Join(", ", roles));
            return true;
        }
    }
}
