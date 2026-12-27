using System.Collections.Generic;
using Exiled.API.Interfaces;
using PlayerRoles;
using SCPBuff.Config;

namespace SCPBuff.Exiled
{
    public class PluginConfig : IConfig, IBuffConfig
    {
        public bool IsEnabled { get; set; } = true;
        public bool Debug { get; set; }

        public string Language { get; set; } = "en";
        public bool SkipBypassPlayers { get; set; } = true;
        public List<RoleTypeId> FallbackRoles { get; set; } = Defaults.FallbackRoles();
        public Dictionary<RoleTypeId, RoleSettings> RoleConfigs { get; set; } = Defaults.Roles();
    }
}
