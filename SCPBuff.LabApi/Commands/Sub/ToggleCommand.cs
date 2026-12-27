using System.Collections.Generic;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public abstract class ToggleCommand : ISubcommand
    {
        public abstract IReadOnlyList<string> Names { get; }
        public string Usage => Lang.Get("usage_" + Names[0]);
        public int MinArguments => 1;

        protected abstract bool Enabled { get; }

        public bool Execute(BuffService service, string[] args, out string response)
        {
            if (!ArgumentParser.TryRoles(args[0], service, out var roles, out response))
                return false;

            service.SetEnabled(roles, Enabled);
            response = Lang.Get(Enabled ? "roles_on" : "roles_off", string.Join(", ", roles));
            return true;
        }
    }
}
