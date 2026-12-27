using System.Collections.Generic;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public class StatusCommand : ISubcommand
    {
        public IReadOnlyList<string> Names { get; } = new[] { "status", "info" };
        public string Usage => Lang.Get("usage_status");
        public int MinArguments => 1;

        public bool Execute(BuffService service, string[] args, out string response)
        {
            if (!ArgumentParser.TryRole(args[0], out var role))
            {
                response = Lang.Get("unknown_role", args[0]);
                return false;
            }

            response = ListCommand.Format(service, role) + (role.IsProtected() ? $" ({Lang.Get("system_mark")})" : string.Empty);
            return true;
        }
    }
}
