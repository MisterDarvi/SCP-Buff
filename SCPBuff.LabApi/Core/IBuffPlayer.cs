using PlayerRoles;

namespace SCPBuff.Core
{
    public interface IBuffPlayer
    {
        int Id { get; }
        string Nickname { get; }
        RoleTypeId Role { get; }
        bool IsAlive { get; }
        bool HasBypass { get; }
        bool HoldsShieldItem { get; }
        object ShieldStat { get; }
        bool GodMode { get; set; }
        void SetHealth(float value);
        float HumeShield { get; set; }
        float MaxHumeShield { get; set; }
        void SetRole(RoleTypeId role);
    }
}
