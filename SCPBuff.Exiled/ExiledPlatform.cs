using System.Collections.Generic;
using System.Linq;
using CommandSystem;
using Exiled.API.Features;
using Exiled.Permissions.Extensions;
using SCPBuff.Config;
using SCPBuff.Core;

namespace SCPBuff.Exiled
{
    internal sealed class ExiledPlatform : IPlatform
    {
        private readonly IBuffConfig _config;

        public ExiledPlatform(IBuffConfig config) => _config = config;

        public IEnumerable<IBuffPlayer> Players => Player.List.Select(p => new ExiledPlayer(p));

        public IBuffPlayer Find(int id) => Players.FirstOrDefault(p => p.Id == id);

        public bool HasPermission(ICommandSender sender, string permission) => sender.CheckPermission(permission);

        public void Info(string message) => Log.Info(message);

        public void Debug(string message)
        {
            if (_config.Debug)
                Log.Debug(message);
        }

        public void Error(string message) => Log.Error(message);
    }
}
