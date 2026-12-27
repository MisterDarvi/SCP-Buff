using Exiled.API.Features;
using PlayerRoles;
using PlayerStatsSystem;
using SCPBuff.Core;

namespace SCPBuff.Exiled
{
    internal sealed class ExiledPlayer : IBuffPlayer
    {
        private readonly Player _player;

        public ExiledPlayer(Player player) => _player = player;

        public int Id => _player.Id;
        public string Nickname => _player.Nickname;
        public RoleTypeId Role => _player.Role.Type;
        public bool IsAlive => _player.IsAlive;
        public bool HasBypass => _player.IsBypassModeEnabled;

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
            _player.RoleManager.ServerSetRole(role, RoleChangeReason.RemoteAdmin);
    }
}
