using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using PlayerRoles;
using SCPBuff.Config;
using SCPBuff.Storage;
using SCPBuff.Localization;

namespace SCPBuff.Core
{
    public class BuffService
    {
        private const float SpawnDelay = 0.2f;

        private readonly IPlatform _platform;
        private readonly OverrideStore _store;
        private readonly Random _random = new Random();

        private readonly HashSet<int> _grantedGod = new HashSet<int>();

        private bool _active = true;

        public BuffService(IPlatform platform, IBuffConfig config, OverrideStore store)
        {
            _platform = platform;
            Config = config;
            _store = store;
            Shields = new HumeShieldGuard(platform);
        }

        public static BuffService Current { get; set; }

        public IBuffConfig Config { get; }

        public IPlatform Platform => _platform;

        public HumeShieldGuard Shields { get; }

        public RoleSettings Resolve(RoleTypeId role)
        {
            Config.RoleConfigs.TryGetValue(role, out var cfg);
            var change = role.IsProtected() ? null : _store.Get(role);

            return new RoleSettings
            {
                Health = change?.Health ?? cfg?.Health ?? 0,
                HumeShield = change?.HumeShield ?? cfg?.HumeShield ?? 0,
                IsEnabled = role.IsProtected() || (change?.Enabled ?? cfg?.IsEnabled ?? true),
                IsGod = change?.God ?? cfg?.IsGod ?? false,
            };
        }

        public void OnSpawned(int playerId, RoleTypeId role)
        {
            Shields.Forget(playerId);

            Timing.CallDelayed(SpawnDelay, () =>
            {
                try
                {
                    var player = _active ? _platform.Find(playerId) : null;

                    if (player != null && player.Role == role)
                        Apply(player);
                }
                catch (Exception e)
                {
                    _platform.Error(Lang.Get("spawn_error", e));
                }
            });
        }

        public void Forget(int playerId)
        {
            _grantedGod.Remove(playerId);
            Shields.Forget(playerId);
        }

        public void ResetRound()
        {
            _grantedGod.Clear();
            Shields.Clear();
        }

        public void Shutdown()
        {
            _active = false;
            Shields.Stop();
            foreach (var player in _platform.Players.Where(p => _grantedGod.Contains(p.Id)).ToList())
                player.GodMode = false;
            _grantedGod.Clear();
        }

        public void SetHealth(RoleTypeId role, float value)
        {
            _store.Edit(role).Health = value;
            _store.Save();
            foreach (var player in Living(role))
                player.SetHealth(value);
        }

        public void SetHumeShield(RoleTypeId role, float value)
        {
            _store.Edit(role).HumeShield = value;
            _store.Save();
            foreach (var player in Living(role))
            {
                if (value > 0)
                    GiveShield(player, value);
                else
                    Shields.Forget(player.Id);
            }
        }

        public void SetGod(IReadOnlyCollection<RoleTypeId> roles, bool enabled)
        {
            foreach (var role in roles)
                _store.Edit(role).God = enabled;
            _store.Save();

            foreach (var player in _platform.Players.Where(p => roles.Contains(p.Role)).ToList())
            {
                SyncGod(player, enabled);

                if (!enabled)
                    player.GodMode = false;
            }
        }

        public void SetEnabled(IReadOnlyCollection<RoleTypeId> roles, bool enabled)
        {
            foreach (var role in roles)
                _store.Edit(role).Enabled = enabled;
            _store.Save();

            if (enabled)
                return;

            foreach (var player in _platform.Players.Where(p => p.IsAlive && roles.Contains(p.Role)).ToList())
                Apply(player);
        }

        public void Reset(IReadOnlyCollection<RoleTypeId> roles)
        {
            foreach (var role in roles)
                _store.Remove(role);
            _store.Save();
            Refresh(roles);
        }

        public void Reload()
        {
            _store.Load();
            Refresh(null);
        }

        private void Refresh(IReadOnlyCollection<RoleTypeId> roles)
        {
            foreach (var player in _platform.Players.Where(p => roles == null || roles.Contains(p.Role)).ToList())
                Apply(player);
        }

        private IEnumerable<IBuffPlayer> Living(RoleTypeId role) =>
            _platform.Players
                .Where(p => p.IsAlive && p.Role == role && !(Config.SkipBypassPlayers && p.HasBypass))
                .ToList();

        private void Apply(IBuffPlayer player)
        {
            if (Config.SkipBypassPlayers && player.HasBypass)
                return;

            var role = player.Role;
            var settings = Resolve(role);

            if (!settings.IsEnabled)
            {
                Replace(player, role);
                return;
            }

            SyncGod(player, settings.IsGod);

            if (role.IsProtected() || !player.IsAlive)
                return;

            if (settings.Health > 0)
                player.SetHealth(settings.Health);
            if (settings.HumeShield > 0)
                GiveShield(player, settings.HumeShield);
            else
                Shields.Forget(player.Id);

            if (Config.Debug)
                _platform.Debug($"{player.Nickname} ({role}): HP={settings.Health}, HS={settings.HumeShield}, God={settings.IsGod}");
        }

        private void GiveShield(IBuffPlayer player, float value)
        {
            Shields.Forget(player.Id);
            player.MaxHumeShield = value;
            player.HumeShield = value;
            Shields.Track(player, value);
        }

        private void SyncGod(IBuffPlayer player, bool shouldBeGod)
        {
            if (shouldBeGod)
            {
                if (!player.GodMode)
                {
                    player.GodMode = true;
                    _grantedGod.Add(player.Id);
                }
            }
            else if (_grantedGod.Remove(player.Id))
            {
                player.GodMode = false;
            }
        }

        private void Replace(IBuffPlayer player, RoleTypeId disabled)
        {
            var options = (Config.FallbackRoles ?? new List<RoleTypeId>())
                .Where(r => r != disabled && r != RoleTypeId.None && Resolve(r).IsEnabled)
                .ToList();

            var next = options.Count > 0 ? options[_random.Next(options.Count)] : RoleTypeId.Spectator;
            player.SetRole(next);

            if (Config.Debug)
                _platform.Debug(Lang.Get("role_replaced", player.Nickname, disabled, next));
        }
    }
}
