using System;
using System.Linq;
using CommandSystem;
using SCPBuff.Commands.Sub;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands
{
    [CommandHandler(typeof(RemoteAdminCommandHandler))]
    [CommandHandler(typeof(GameConsoleCommandHandler))]
    public class ScpBuffCommand : ICommand
    {
        private const string Permission = "scpbuff.admin";

        private static readonly ISubcommand[] Subcommands =
        {
            new ListCommand(), new StatusCommand(),
            new HealthCommand(), new HumeShieldCommand(), new GodCommand(),
            new EnableCommand(), new DisableCommand(),
            new ResetCommand(), new ReloadCommand(),
        };

        public string Command => "scpbuff";
        public string[] Aliases { get; } = { "buff", "scpconfig" };
        public string Description => Lang.Get("description");

        public bool Execute(ArraySegment<string> arguments, ICommandSender sender, out string response)
        {
            var service = BuffService.Current;
            if (service == null)
            {
                response = Lang.Get("plugin_disabled");
                return false;
            }

            if (!service.Platform.HasPermission(sender, Permission))
            {
                response = Lang.Get("no_permission", Permission);
                return false;
            }

            var args = arguments.ToArray();
            var sub = args.Length == 0 ? null
                : Subcommands.FirstOrDefault(s => s.Names.Contains(args[0].ToLowerInvariant()));

            if (sub == null)
            {
                response = "SCPBuff:\n" + string.Join("\n", Subcommands.Select(s => "  scpbuff " + s.Usage));
                return args.Length == 0;
            }

            var rest = args.Skip(1).ToArray();
            if (rest.Length < sub.MinArguments)
            {
                response = Lang.Get("usage", sub.Usage);
                return false;
            }

            try
            {
                return sub.Execute(service, rest, out response);
            }
            catch (Exception e)
            {
                service.Platform.Error(Lang.Get("command_exception", e));
                response = Lang.Get("command_error");
                return false;
            }
        }
    }
}
