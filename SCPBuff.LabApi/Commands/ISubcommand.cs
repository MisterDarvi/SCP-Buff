using System.Collections.Generic;
using SCPBuff.Core;

namespace SCPBuff.Commands
{
    public interface ISubcommand
    {
        IReadOnlyList<string> Names { get; }
        string Usage { get; }
        int MinArguments { get; }
        bool Execute(BuffService service, string[] args, out string response);
    }
}
