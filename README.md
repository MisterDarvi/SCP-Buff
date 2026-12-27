# SCP-Buff

SCPBuff is a plugin for SCP: Secret Laboratory servers that gives administrators flexible control over game balance. It lets you fine-tune the stats of SCPs and other roles, including health (HP) and Hume Shield (HS).


| Framework | Version | File to download |
|:---------:|:-------:|:----------------:|
| EXILED | 9.15.3+ | [`SCPBuff-Exiled.dll`](https://github.com/MisterDarvi/SCP-Buff/releases) |
| LabAPI | 1.1.7+ | [`SCPBuff-LabAPI.dll`](https://github.com/MisterDarvi/SCP-Buff/releases) |

> Install **only one** of the two DLLs.

## 🍵 Features

- 📊 HP and Hume Shield for any role, both SCPs and humans
- 🔒 Disabled roles are replaced with a random fallback role
- 👑 God mode per role (god mode given by admins is left untouched)
- 💬 In-game commands, saved between restarts
- 🌍 6 languages: English, Russian, French, Portuguese, German, Polish

## 💿 Installation

### EXILED
1. Download `SCPBuff-Exiled.dll` from [Releases](https://github.com/MisterDarvi/SCP-Buff/releases).
2. Put it into `EXILED/Plugins/`.
3. Restart the server.

Harmony (`0Harmony.dll`) normally comes with EXILED.
Config: the `scpbuff` section of `EXILED/Configs/<port>-config.yml`.

### LabAPI
1. Download `SCPBuff-LabAPI.dll` from [Releases](https://github.com/MisterDarvi/SCP-Buff/releases).
2. Put it into `LabAPI/plugins/<port>/` (or `global`).
3. **Harmony is required.** If `0Harmony.dll` is not installed yet, download [Lib.Harmony 2.2.2](https://www.nuget.org/packages/Lib.Harmony/2.2.2), open the `.nupkg` as a zip archive and copy `lib/net48/0Harmony.dll` into `LabAPI/dependencies/<port>/` (or `global`).
4. Restart the server.

Config: `LabAPI/configs/<port>/SCPBuff/config.yml`.

## ⚙️ Configuration

```yaml
debug: false
# en, ru, fr, pt, de, pl
language: en
# do not touch players with bypass mode
skip_bypass_players: true
# given instead of a disabled role
fallback_roles:
- ClassD
- Scientist
- FacilityGuard
role_configs:
  Scp173:
    health: 4500
    hume_shield: 750
    is_enabled: true
    is_god: false
  ClassD:
    health: 100
    hume_shield: 0
    is_enabled: true
    is_god: false
```

`0` in `health` or `hume_shield` keeps the game value. Restart the server after changing the config.
EXILED also has the standard `is_enabled` option for the whole plugin.

## ⌨️ Commands

Permission: `scpbuff.admin`. Aliases: `buff`, `scpconfig`.

| Command | Description |
|---|---|
| `scpbuff list` | Show all configured roles |
| `scpbuff status <role>` | Show one role |
| `scpbuff hp <roles\|all> <number>` | Set HP |
| `scpbuff hs <roles\|all> <number>` | Set Hume Shield |
| `scpbuff god <roles\|all> <on/off>` | Toggle god mode |
| `scpbuff enable <roles\|all>` | Enable roles |
| `scpbuff disable <roles\|all>` | Disable roles |
| `scpbuff reset <roles\|all>` | Restore config values |
| `scpbuff reload` | Reread `overrides.txt` |

Several roles are separated by commas: `scpbuff hp 173,096 5000`.

Command changes are stored in `overrides.txt` and take priority over the config.

## 🐞 Bugs

Report bugs or get help on Discord: **@mrdarvi**

## 📷 Screenshot

![scpbuff](https://github.com/user-attachments/assets/08bda5bb-d846-441f-9b08-e3070a33834f)
