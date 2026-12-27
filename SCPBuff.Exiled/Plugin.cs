using System;
using System.IO;
using Exiled.API.Features;
using SCPBuff.Core;
using SCPBuff.Storage;
using SCPBuff.Localization;

namespace SCPBuff.Exiled
{
    public class SCPBuffPlugin : Plugin<PluginConfig>
    {
        private EventHandlers _events;

        public override string Name => "SCPBuff";
        public override string Prefix => "scpbuff";
        public override string Author => "MrDarvi";
        public override Version Version => new Version(2, 1, 0);
        public override Version RequiredExiledVersion => new Version(9, 15, 3);

        public override void OnEnabled()
        {
            var platform = new ExiledPlatform(Config);
            if (!Lang.Use(Config.Language))
                platform.Error($"Unknown language '{Config.Language}', using English.");

            var store = new OverrideStore(Path.Combine(Paths.Configs, "SCPBuff", "overrides.txt"), platform.Error);

            LegacyImporter.Run(store, Config,
                Path.Combine(Paths.Configs, "scpbuff_disabled_roles.txt"),
                Path.Combine(Paths.Configs, "scpbuff_godmode_roles.txt"),
                Path.Combine(Paths.Configs, "scpbuff_role_configs.txt"),
                platform.Info);
            store.Load();

            BuffService.Current = new BuffService(platform, Config, store);
            _events = new EventHandlers(BuffService.Current);
            _events.Register();
            BuffService.Current.Shields.Start();
            try
            {
                HumeShieldLock.Install();
            }
            catch (Exception e)
            {
                platform.Error(e.ToString());
            }

            base.OnEnabled();
        }

        public override void OnDisabled()
        {
            HumeShieldLock.Uninstall();
            _events?.Unregister();
            _events = null;
            BuffService.Current?.Shutdown();
            BuffService.Current = null;
            base.OnDisabled();
        }
    }
}
