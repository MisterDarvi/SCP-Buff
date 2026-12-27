using System;
using System.Collections.Generic;
using System.Linq;
using MEC;
using PlayerRoles;
using UnityEngine;

namespace SCPBuff.Core
{
    public class HumeShieldGuard
    {
        private sealed class Shield
        {
            public IBuffPlayer Player;
            public RoleTypeId Role;
            public float Max;
            public float Pool;
            public object Stat;
            public int DamageFrame = -1;
        }

        private readonly IPlatform _platform;
        private readonly Dictionary<int, Shield> _shields = new Dictionary<int, Shield>();
        private readonly Dictionary<object, Shield> _byStat = new Dictionary<object, Shield>();
        private CoroutineHandle _loop;

        public HumeShieldGuard(IPlatform platform) => _platform = platform;

        public void Start() => _loop = Timing.RunCoroutine(Loop());

        public void Stop()
        {
            Timing.KillCoroutines(_loop);
            Clear();
        }

        public void Clear()
        {
            _shields.Clear();
            _byStat.Clear();
        }

        public void Forget(int playerId)
        {
            if (!_shields.TryGetValue(playerId, out var shield))
                return;

            _byStat.Remove(shield.Stat);
            _shields.Remove(playerId);
        }

        public void Track(IBuffPlayer player, float value)
        {
            Forget(player.Id);
            if (value <= 0)
                return;

            var shield = new Shield { Player = player, Role = player.Role, Max = value, Pool = value, Stat = player.ShieldStat };
            _shields[player.Id] = shield;
            _byStat[shield.Stat] = shield;
        }

        public void BeforeDamage(IBuffPlayer player)
        {
            if (!TryGet(player, out var shield))
                return;

            Restore(player, shield);
            shield.DamageFrame = Time.frameCount;
        }

        public void AfterDamage(IBuffPlayer player)
        {
            if (TryGet(player, out var shield))
                shield.Pool = Math.Max(0, Math.Min(player.HumeShield, shield.Max));
        }

        public void FilterCurrent(object stat, ref float value)
        {
            if (!TryGetLocked(stat, out var shield) || !shield.Player.HoldsShieldItem)
                return;

            if (shield.DamageFrame == Time.frameCount && value <= shield.Pool)
                return;

            value = shield.Pool;
        }

        public void FilterMax(object stat, ref float value)
        {
            if (TryGetLocked(stat, out var shield) && value < shield.Max)
                value = shield.Max;
        }

        private bool TryGetLocked(object stat, out Shield shield) =>
            _byStat.TryGetValue(stat, out shield) && shield.Player.IsAlive && shield.Player.Role == shield.Role;

        public void Tick()
        {
            foreach (var pair in _shields.ToList())
            {
                var shield = pair.Value;
                var player = shield.Player;
                if (!player.IsAlive || player.Role != shield.Role)
                {
                    Forget(pair.Key);
                    continue;
                }

                if (!player.HoldsShieldItem && player.HumeShield > shield.Pool)
                    shield.Pool = Math.Min(player.HumeShield, shield.Max);

                Restore(player, shield);
            }
        }

        private bool TryGet(IBuffPlayer player, out Shield shield) =>
            _shields.TryGetValue(player.Id, out shield) && player.IsAlive && player.Role == shield.Role;

        private static void Restore(IBuffPlayer player, Shield shield)
        {
            if (player.MaxHumeShield < shield.Max)
                player.MaxHumeShield = shield.Max;
            if (player.HumeShield < shield.Pool || (player.HoldsShieldItem && player.HumeShield > shield.Pool))
                player.HumeShield = shield.Pool;
        }

        private IEnumerator<float> Loop()
        {
            while (true)
            {
                yield return Timing.WaitForOneFrame;

                try
                {
                    Tick();
                }
                catch (Exception e)
                {
                    _platform.Error(e.ToString());
                }
            }
        }
    }
}
