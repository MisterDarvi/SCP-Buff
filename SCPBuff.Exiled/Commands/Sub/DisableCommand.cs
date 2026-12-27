using System.Collections.Generic;

namespace SCPBuff.Commands.Sub
{
    public class DisableCommand : ToggleCommand
    {
        public override IReadOnlyList<string> Names { get; } = new[] { "disable" };
        protected override bool Enabled => false;
    }
}
