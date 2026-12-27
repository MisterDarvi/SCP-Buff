using System.Collections.Generic;
using PlayerRoles;
using SCPBuff.Config;

namespace SCPBuff.LabApi
{
    public class PluginConfig : IBuffConfig
    {
        public bool Debug { get; set; }

        public string Language { get; set; } = "en";
        public bool SkipBypassPlayers { get; set; } = true;
        public List<RoleTypeId> FallbackRoles { get; set; } = Defaults.FallbackRoles();
        public Dictionary<RoleTypeId, RoleSettings> RoleConfigs { get; set; } = Defaults.Roles();
    }
}
