using System.Collections.Generic;

namespace SCPBuff.Commands.Sub
{
    public class EnableCommand : ToggleCommand
    {
        public override IReadOnlyList<string> Names { get; } = new[] { "enable" };
        protected override bool Enabled => true;
    }
}
