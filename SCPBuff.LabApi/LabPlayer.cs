using LabApi.Features.Wrappers;
using PlayerRoles;
using PlayerStatsSystem;
using SCPBuff.Core;

namespace SCPBuff.LabApi
{
    internal sealed class LabPlayer : IBuffPlayer
    {
        private readonly Player _player;

        public LabPlayer(Player player) => _player = player;

        public int Id => _player.PlayerId;
        public string Nickname => _player.Nickname;
        public RoleTypeId Role => _player.Role;
        public bool IsAlive => _player.IsAlive;
        public bool HasBypass => _player.IsBypassEnabled;

        public bool HoldsShieldItem
        {
            get
            {
                var item = _player.CurrentItem;
                return item != null && (item.Type == ItemType.GunSCP127 || item.Type == ItemType.SCP1509);
            }
        }

        public object ShieldStat => _player.ReferenceHub.playerStats.GetModule<HumeShieldStat>();

        public bool GodMode
        {
            get => _player.IsGodModeEnabled;
            set => _player.IsGodModeEnabled = value;
        }

        public void SetHealth(float value)
        {
            _player.MaxHealth = value;
            _player.Health = value;
        }

        public float HumeShield
        {
            get => _player.HumeShield;
            set => _player.HumeShield = value;
        }

        public float MaxHumeShield
        {
            get => _player.MaxHumeShield;
            set => _player.MaxHumeShield = value;
        }

        public void SetRole(RoleTypeId role) =>
            _player.SetRole(role, RoleChangeReason.RemoteAdmin);
    }
}
