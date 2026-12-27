using System.Collections.Generic;
using PlayerRoles;

namespace SCPBuff.Core
{
    public static class RoleRules
    {
        public static readonly HashSet<RoleTypeId> Protected = new HashSet<RoleTypeId>
        {
            RoleTypeId.None, RoleTypeId.Spectator, RoleTypeId.Tutorial,
            RoleTypeId.Overwatch, RoleTypeId.Filmmaker,
        };

        public static bool IsProtected(this RoleTypeId role) => Protected.Contains(role);
    }
}
