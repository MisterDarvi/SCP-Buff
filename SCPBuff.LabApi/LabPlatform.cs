using System.Collections.Generic;
using System.Linq;
using CommandSystem;
using LabApi.Features.Console;
using LabApi.Features.Permissions;
using LabApi.Features.Wrappers;
using SCPBuff.Config;
using SCPBuff.Core;

namespace SCPBuff.LabApi
{
    internal sealed class LabPlatform : IPlatform
    {
        private readonly IBuffConfig _config;

        public LabPlatform(IBuffConfig config) => _config = config;

        public IEnumerable<IBuffPlayer> Players => Player.ReadyList.Select(p => new LabPlayer(p));

        public IBuffPlayer Find(int id) => Players.FirstOrDefault(p => p.Id == id);

        public bool HasPermission(ICommandSender sender, string permission) => sender.HasPermissions(permission);

        public void Info(string message) => Logger.Info(message);

        public void Debug(string message) => Logger.Debug(message, _config.Debug);

        public void Error(string message) => Logger.Error(message);
    }
}
