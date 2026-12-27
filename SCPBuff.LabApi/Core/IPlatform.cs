using System.Collections.Generic;
using CommandSystem;

namespace SCPBuff.Core
{
    public interface IPlatform
    {
        IEnumerable<IBuffPlayer> Players { get; }
        IBuffPlayer Find(int id);
        bool HasPermission(ICommandSender sender, string permission);
        void Info(string message);
        void Debug(string message);
        void Error(string message);
    }
}
