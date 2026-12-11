# Gaming Companion

A Windows desktop gaming companion, starting with **Marathon**.

## Goals
- A compact companion view for quick reference.
- An expandable panel for builds, objectives, maps and item references.
- Local-first personal tracking.
- Modular game integrations so additional games can be added without coupling them to the core app.

## Safety and compatibility
The first release is a standalone Windows companion window. It does **not** inject into a game, read game memory, hook graphics APIs, or attempt to bypass anti-cheat. Do not assume an always-on-top or in-game overlay is permitted: verify current Bungie rules and technical compatibility before enabling any overlay behaviour. Game detection will be limited to ordinary Windows process/window information.

## Initial stack
- C# / .NET 8
- WPF desktop UI
- MVVM-friendly separation
- Local persistence planned (SQLite)

## Development
Open `src/GamingCompanion.sln` in Visual Studio 2022 (with the .NET desktop development workload) or build on Windows with:

```powershell
dotnet build src/GamingCompanion.sln
dotnet run --project src/GamingCompanion.App
```

## v0.1 scope
- [x] Standalone Windows desktop shell
- [x] Marathon-first dashboard concept
- [x] Runner build/loadout manager
- [ ] Contract and progression tracker
- [ ] Map and loot reference library
- [x] Local save/load
- [ ] Safe game-process detection
- [ ] Compact and expanded layouts

Live game-state extraction and unsupported in-game overlays are explicitly out of scope until a safe, permitted source is confirmed.

## Runner loadout manager

Open **Open loadout manager** from the Marathon dashboard to create, edit, save and delete Runner configurations. Each loadout includes a name, shell, play style/role, primary and secondary weapons, implants/upgrades, equipment/consumables, and notes. Data is stored locally at:

`%LocalAppData%\\GamingCompanion\\Marathon\\runner-loadouts.json`

Loadouts are personal notes and are not automatically read from or written into the game.
