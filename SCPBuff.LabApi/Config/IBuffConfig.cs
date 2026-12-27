using System.Collections.Generic;
using PlayerRoles;

namespace SCPBuff.Config
{
    public interface IBuffConfig
    {
        bool Debug { get; }
        bool SkipBypassPlayers { get; }
        List<RoleTypeId> FallbackRoles { get; }
        Dictionary<RoleTypeId, RoleSettings> RoleConfigs { get; }
    }
}
