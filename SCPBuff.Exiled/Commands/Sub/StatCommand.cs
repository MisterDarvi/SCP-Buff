using System.Collections.Generic;
using PlayerRoles;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public abstract class StatCommand : ISubcommand
    {
        public abstract IReadOnlyList<string> Names { get; }
        public abstract string Usage { get; }
        public int MinArguments => 2;

        protected abstract bool AllowZero { get; }

        protected abstract void Set(BuffService service, RoleTypeId role, float value);

        public bool Execute(BuffService service, string[] args, out string response)
        {
            if (!ArgumentParser.TryRoles(args[0], service, out var roles, out response))
                return false;

            if (!ArgumentParser.TryValue(args[1], out var value) || (!AllowZero && value <= 0))
            {
                response = Lang.Get("invalid_value", args[1]);
                return false;
            }

            foreach (var role in roles)
                Set(service, role, value);

            response = Lang.Get("saved", Names[0].ToUpperInvariant(), value, string.Join(", ", roles));
            return true;
        }
    }
}
