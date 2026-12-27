using System.Collections.Generic;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public class ReloadCommand : ISubcommand
    {
        public IReadOnlyList<string> Names { get; } = new[] { "reload" };
        public string Usage => Lang.Get("usage_reload");
        public int MinArguments => 0;

        public bool Execute(BuffService service, string[] args, out string response)
        {
            service.Reload();
            response = Lang.Get("reload_done");
            return true;
        }
    }
}
