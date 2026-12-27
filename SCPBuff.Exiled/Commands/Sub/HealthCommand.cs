using System.Collections.Generic;
using PlayerRoles;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public class HealthCommand : StatCommand
    {
        public override IReadOnlyList<string> Names { get; } = new[] { "hp", "health" };
        public override string Usage => Lang.Get("usage_hp");
        protected override bool AllowZero => false;

        protected override void Set(BuffService service, RoleTypeId role, float value) => service.SetHealth(role, value);
    }
}
