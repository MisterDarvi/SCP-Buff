using System;
using System.IO;
using LabApi.Loader;
using LabApi.Loader.Features.Plugins;
using SCPBuff.Core;
using SCPBuff.Storage;
using SCPBuff.Localization;

namespace SCPBuff.LabApi
{
    public class SCPBuffPlugin : Plugin<PluginConfig>
    {
        private EventHandlers _events;

        public override string Name => "SCPBuff";
        public override string Description => "HP, Hume Shield and god mode for every role";
        public override string Author => "MrDarvi";
        public override Version Version => new Version(2, 1, 0);
        public override Version RequiredApiVersion => new Version(1, 1, 7);

        public override void Enable()
        {
            var platform = new LabPlatform(Config);
            if (!Lang.Use(Config.Language))
                platform.Error($"Unknown language '{Config.Language}', using English.");

            var directory = this.GetConfigDirectory().FullName;
            var store = new OverrideStore(Path.Combine(directory, "overrides.txt"), platform.Error);

            LegacyImporter.Run(store, Config,
                Path.Combine(directory, "disabled_roles.txt"),
                Path.Combine(directory, "godmode_roles.txt"),
                Path.Combine(directory, "role_configs.txt"),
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
        }

        public override void Disable()
        {
            HumeShieldLock.Uninstall();
            _events?.Unregister();
            _events = null;
            BuffService.Current?.Shutdown();
            BuffService.Current = null;
        }
    }
}
