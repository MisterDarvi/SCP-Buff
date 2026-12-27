using System.Collections.Generic;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public class ResetCommand : ISubcommand
    {
        public IReadOnlyList<string> Names { get; } = new[] { "reset" };
        public string Usage => Lang.Get("usage_reset");
        public int MinArguments => 1;

        public bool Execute(BuffService service, string[] args, out string response)
        {
            if (!ArgumentParser.TryRoles(args[0], service, out var roles, out response))
                return false;

            service.Reset(roles);
            response = Lang.Get("reset_done", string.Join(", ", roles));
            return true;
        }
    }
}
