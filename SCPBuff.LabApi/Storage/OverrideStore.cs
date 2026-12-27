using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using PlayerRoles;
using SCPBuff.Localization;

namespace SCPBuff.Storage
{
    public class OverrideStore
    {
        private readonly Dictionary<RoleTypeId, RoleOverride> _items = new Dictionary<RoleTypeId, RoleOverride>();
        private readonly Action<string> _log;

        public OverrideStore(string path, Action<string> log)
        {
            FilePath = path;
            _log = log;
        }

        public string FilePath { get; }

        public RoleOverride Get(RoleTypeId role) => _items.TryGetValue(role, out var item) ? item : null;

        public RoleOverride Edit(RoleTypeId role)
        {
            if (!_items.TryGetValue(role, out var item))
                _items[role] = item = new RoleOverride();
            return item;
        }

        public void Remove(RoleTypeId role) => _items.Remove(role);

        public void Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                {
                    _items.Clear();
                    return;
                }

                var lines = File.ReadAllLines(FilePath);
                _items.Clear();
                foreach (var line in lines)
                {
                    var p = line.Split(';');
                    if (p.Length != 5 || !Enum.TryParse(p[0], out RoleTypeId role))
                        continue;

                    _items[role] = new RoleOverride
                    {
                        Health = ReadFloat(p[1]),
                        HumeShield = ReadFloat(p[2]),
                        Enabled = ReadBool(p[3]),
                        God = ReadBool(p[4]),
                    };
                }
            }
            catch (Exception e)
            {
                _log(Lang.Get("load_failed", FilePath, e.Message));
            }
        }

        public void Save()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                var temp = FilePath + ".tmp";
                File.WriteAllLines(temp, _items.Select(i => string.Join(";",
                    i.Key.ToString(), Write(i.Value.Health), Write(i.Value.HumeShield),
                    Write(i.Value.Enabled), Write(i.Value.God))));

                if (File.Exists(FilePath))
                    File.Replace(temp, FilePath, null);
                else
                    File.Move(temp, FilePath);
            }
            catch (Exception e)
            {
                _log(Lang.Get("save_failed", FilePath, e.Message));
            }
        }

        private static float? ReadFloat(string s) =>
            float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out var v) ? v : (float?)null;

        private static bool? ReadBool(string s) => bool.TryParse(s, out var v) ? v : (bool?)null;

        private static string Write(float? v) => v?.ToString(CultureInfo.InvariantCulture) ?? "-";

        private static string Write(bool? v) => v?.ToString() ?? "-";
    }
}
