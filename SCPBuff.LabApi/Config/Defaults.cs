using System.Collections.Generic;
using PlayerRoles;

namespace SCPBuff.Config
{
    public static class Defaults
    {
        public static List<RoleTypeId> FallbackRoles() => new List<RoleTypeId>
        {
            RoleTypeId.ClassD, RoleTypeId.Scientist, RoleTypeId.FacilityGuard,
        };

        public static Dictionary<RoleTypeId, RoleSettings> Roles()
        {
            var roles = new Dictionary<RoleTypeId, RoleSettings>
            {
                [RoleTypeId.Scp173] = New(4500, 750),
                [RoleTypeId.Scp096] = New(3000, 500),
                [RoleTypeId.Scp106] = New(2300, 350),
                [RoleTypeId.Scp049] = New(2500, 300),
                [RoleTypeId.Scp939] = New(2700, 350),
                [RoleTypeId.Scp3114] = New(1250, 350),
                [RoleTypeId.Scp0492] = New(400, 100),
                [RoleTypeId.Scp079] = New(0, 0),
            };

            foreach (var human in new[]
            {
                RoleTypeId.ClassD, RoleTypeId.Scientist, RoleTypeId.FacilityGuard,
                RoleTypeId.ChaosConscript, RoleTypeId.ChaosRepressor, RoleTypeId.ChaosMarauder, RoleTypeId.ChaosRifleman,
                RoleTypeId.NtfPrivate, RoleTypeId.NtfSergeant, RoleTypeId.NtfSpecialist, RoleTypeId.NtfCaptain,
            })
                roles[human] = New(100, 0);

            return roles;
        }

        private static RoleSettings New(float health, float humeShield) =>
            new RoleSettings { Health = health, HumeShield = humeShield };
    }
}
