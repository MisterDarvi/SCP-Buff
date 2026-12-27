using Exiled.Events.EventArgs.Player;
using SCPBuff.Core;
using PlayerEvents = Exiled.Events.Handlers.Player;
using ServerEvents = Exiled.Events.Handlers.Server;

namespace SCPBuff.Exiled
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

        private void OnSpawned(SpawnedEventArgs ev)
        {
            if (ev.Player != null)
                _service.OnSpawned(ev.Player.Id, ev.Player.Role.Type);
        }

        private void OnLeft(LeftEventArgs ev) => _service.Forget(ev.Player.Id);

        private void OnHurting(HurtingEventArgs ev)
        {
            if (ev.Player != null)
                _service.Shields.BeforeDamage(new ExiledPlayer(ev.Player));
        }

        private void OnHurt(HurtEventArgs ev)
        {
            if (ev.Player != null)
                _service.Shields.AfterDamage(new ExiledPlayer(ev.Player));
        }

        private void OnWaiting() => _service.ResetRound();
    }
}
