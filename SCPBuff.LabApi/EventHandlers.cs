using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using SCPBuff.Core;

namespace SCPBuff.LabApi
{
    internal sealed class EventHandlers
    {
        private readonly BuffService _service;

        public EventHandlers(BuffService service) => _service = service;

        public void Register()
        {
            PlayerEvents.Spawned += OnSpawned;
            PlayerEvents.Left += OnLeft;
            PlayerEvents.Hurting += OnHurting;
            PlayerEvents.Hurt += OnHurt;
            ServerEvents.WaitingForPlayers += OnWaiting;
        }

        public void Unregister()
        {
            PlayerEvents.Spawned -= OnSpawned;
            PlayerEvents.Left -= OnLeft;
            PlayerEvents.Hurting -= OnHurting;
            PlayerEvents.Hurt -= OnHurt;
            ServerEvents.WaitingForPlayers -= OnWaiting;
        }

        private void OnSpawned(PlayerSpawnedEventArgs ev)
        {
            if (ev.Player != null)
                _service.OnSpawned(ev.Player.PlayerId, ev.Player.Role);
        }

        private void OnLeft(PlayerLeftEventArgs ev) => _service.Forget(ev.Player.PlayerId);

        private void OnHurting(PlayerHurtingEventArgs ev)
        {
            if (ev.Player != null)
                _service.Shields.BeforeDamage(new LabPlayer(ev.Player));
        }

        private void OnHurt(PlayerHurtEventArgs ev)
        {
            if (ev.Player != null)
                _service.Shields.AfterDamage(new LabPlayer(ev.Player));
        }

        private void OnWaiting() => _service.ResetRound();
    }
}
