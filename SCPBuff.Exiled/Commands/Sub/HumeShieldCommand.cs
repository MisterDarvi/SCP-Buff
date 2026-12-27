using System.Collections.Generic;
using PlayerRoles;
using SCPBuff.Core;
using SCPBuff.Localization;

namespace SCPBuff.Commands.Sub
{
    public class HumeShieldCommand : StatCommand
    {
        public override IReadOnlyList<string> Names { get; } = new[] { "hs", "shield", "humeshield" };
        public override string Usage => Lang.Get("usage_hs");
        protected override bool AllowZero => true;

        protected override void Set(BuffService service, RoleTypeId role, float value) => service.SetHumeShield(role, value);
    }
}
