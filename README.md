# Schedule Fix for Mind Over Magic

**Your mages stay close to home when it's time to sleep, eat or relax, instead of running off across the map to do chores.**

Download: [GitHub Releases](../../releases) · [Nexus Mods](https://www.nexusmods.com/mindovermagic/mods/9)

> **Works with [Mod Menu](https://github.com/Alcar-s-Mods/mom-mod-menu):** change these settings in game, in the Mods tab of the Settings window.

## What it does

In the normal game, a mage who is scheduled to sleep gets up the moment they're fully rested, even if their Sleep block still has hours to go. They wander off to whatever job is available, often on the far side of the map, and when the next block starts (say, breakfast or recreation) they waste time walking back. The same happens when they finish eating or relaxing early.

With Schedule Fix:

- **Sleep, Eating and Recreation blocks are respected.** Once a mage has finished resting, eating or relaxing, they stop picking up ordinary chores until the block is over.
- **They wait nearby.** Instead of wandering, they idle in the room they're already in, or, if you prefer, in the room where their bed is.
- **Rested mages stay in bed** until the Sleep block ends, then get up for whatever comes next.
- **No wasted downtime when work is next.** If the block after Sleeping, Eating or Recreation is Tasks or Classes, mages behave just like in the normal game and can start on jobs early.
- **Important things still get done.** Your direct orders, emergencies (including anything you set to emergency priority, like hunting a Fog Incarnation), combat and drafted mages all work exactly as before.

Both staff and students are affected.

## How to use it

There's nothing to do: once installed, the mod is on whenever you play. Set up your mages' schedules as usual, and they'll stay close to home during their Sleep, Eating and Recreation blocks.

If you want to change how it behaves (for example, have idle mages wait in their bedroom), see [Settings](#settings).

### When the game updates

Game updates can change how mages behave, so **Schedule Fix switches itself off on any game version it hasn't been tested on**. You'll see a short notice at the top of the screen saying so. The game then plays completely normally, just without the mod, until an updated version of Schedule Fix is released. Your saves are not affected.

### Your saves

Schedule Fix doesn't add anything to your save files. You can add it to an existing school and remove it at any time: saves made with the mod load fine without it, and the other way round.

## How to install

**You need:**
- **Mind Over Magic** on Steam, version **v1.0.546** (shown in the game's log as `v1.0.546-1462-fnf-steam`).
- **BepInEx 5**, the free mod loader most Unity game mods use. Version 5.4.23.6 has been tested.

**Steps:**
<!-- shared:install-bepinex -->
1. **Find your game folder.** In Steam, right-click Mind Over Magic → *Manage* → *Browse local files*. The folder that opens is your game folder.
2. **Install BepInEx 5** (skip this if you already have it). Go to the [BepInEx releases page](https://github.com/BepInEx/BepInEx/releases), find the latest **5.4.x** release (not 6), and download the file ending in **win_x64.zip**. Unzip everything into your game folder, so that `winhttp.dll` and a `BepInEx` folder sit next to `mindovermagic.exe`.
3. **Start the game once**, wait for the main menu, then quit. This lets BepInEx set itself up.
<!-- /shared:install-bepinex -->

4. **Install Schedule Fix.** Download `ScheduleFix-<version>.zip` from the [Releases](../../releases) page or from [Nexus Mods](https://www.nexusmods.com/mindovermagic/mods/9), and unzip it into your game folder. It puts the mod at `BepInEx\plugins\ScheduleFix\ScheduleFix.dll`.
5. **Play!** The mod is on as soon as you start the game.

**To uninstall:** delete the folder `<game folder>\BepInEx\plugins\ScheduleFix`. To remove BepInEx as well, delete `winhttp.dll`, `doorstop_config.ini`, `.doorstop_version`, `changelog.txt` and the `BepInEx` folder from the game folder. (Steam's "Verify integrity of game files" doesn't remove these.)

## Settings

Everything works out of the box, so you don't need to change anything. These are the settings and what they do (all are on unless noted):

![Schedule Fix settings in the in-game Mods tab](docs/images/schedule-fix-settings.png)

**General**
- **Enable Schedule Fix**: turn off to disable the whole mod. Mages then behave as in the normal game.

**Schedule**
- **Keep mages home during Sleep**: a mage who is fully rested before their Sleep block ends doesn't go off to do chores. They wait nearby until the block is over.
- **Keep mages home during Eating**: the same for mages who finish eating early.
- **Keep mages home during Recreation**: the same for mages who finish relaxing early.
- **Stay in bed until Sleep ends**: rested mages keep lying in bed until their Sleep block is over. Your orders and emergencies still get them up.
- **Let mages work if Tasks or Classes come next**: mages may start on chores early if their next block is Tasks or Classes, as in the normal game. Turn off to keep them home until the block ends anyway.
- **Where idle mages wait**: in the room they're already in (the default), in the room with their bed, or wandering as in the normal game.

**Advanced** (hidden unless you show advanced settings)
- **Run on untested game versions** (off): after a game update, Schedule Fix switches itself off until it has been updated. Turn on to run it anyway, at your own risk. Takes effect after a restart.
- **Debug logging** (off): writes extra details to the BepInEx log. Only needed when reporting a bug.

**How to change them:**
- **With [Mod Menu](https://github.com/Alcar-s-Mods/mom-mod-menu) installed** (recommended): open the game's Settings window (from the main menu or the pause menu) and go to the Mods tab. Schedule Fix is listed there with checkboxes and these same names, and changes apply right away.
- **Without it:** close the game and open `<game folder>\BepInEx\config\com.alcar.mom.schedulefix.cfg` in Notepad (it appears after you've started the game once with the mod). Above each setting the file explains what to set: `true` means on, `false` means off, and for "Where idle mages wait" it lists `SameArea`, `Bedroom` and `GameDefault`. Save the file and start the game.

## FAQ

**Will it break my save?**
No. The mod doesn't change what's stored in your save. Removing it just brings back the normal behaviour.

**Can mages still respond to emergencies at night?**
Yes. Your direct orders, emergencies, anything you mark as emergency priority (like hunting a Fog Incarnation) and battles all wake them up as usual. Note that in the normal game, first-year students can't hunt at all, and older students need the right spell.

**A mage is just standing around. Is that the mod?**
Probably, if it's during their Sleeping, Eating or Recreation block: that's them waiting for the block to end, close to where they'll need to be next. If you'd rather they wander as in the normal game, set "Where idle mages wait" to wandering (`GameDefault` in the config file).

**Does it work with other mods?**
It works alongside the Nexus trainer that changes how fast sleep and recreation fill: mages finish resting sooner and then wait near their room. Other mods should be fine unless they also change how mages choose jobs during their schedule.

**Does it affect achievements?**
We haven't tested this. Steam achievements are handled by the game itself; the mod doesn't touch them.

**Will it slow down my game?**
No. It was measured in a school with 42 mages: the frame rate was the same with and without it, and the mod used about 1% of one CPU core.

<!-- shared:reporting-a-bug -->
## Reporting a bug

Found a problem? Please let me know, either on the [Issues](../../issues) page here on GitHub or in the Bugs tab of the mod's Nexus Mods page. Include:

- your game version and your Schedule Fix version,
- what happened, and what you expected to happen,
- the file `<game folder>\BepInEx\LogOutput.log` from the session where it happened (drag it into the issue or attach it to your post).
<!-- /shared:reporting-a-bug -->

## Notes for modders

The source is in [`src/ScheduleFix`](src/ScheduleFix). It's a BepInEx 5 plugin using Harmony; each patch lives in its own file under `Patches/`, with a comment saying what it changes. To build it you need the .NET SDK and the game with BepInEx installed:

```
dotnet build src/ScheduleFix -c Release -p:GameDir="<path to your game folder>"
```

- **Plugin GUID:** `com.alcar.mom.schedulefix`. The config file is `BepInEx\config\com.alcar.mom.schedulefix.cfg`; its section and key names are stable.
- **Settings menus:** each setting has two texts. The `ConfigDescription` text is written to the .cfg for people editing the file ("set to true/false"). The `Description` field of `ConfigurationManagerAttributes` holds the tooltip for in-game settings menus ("tick/untick"), alongside `DispName`, `Category` and `Order`, following the BepInEx ConfigurationManager convention. Mod Menu and ConfigurationManager both read these.
- **Compatibility:** the mod postfixes the game's errand availability check and adjusts idle and sleep behaviour only while a mage's schedule block is Sleeping, Eating or Recreation. Mods that patch the same methods should still combine; if something clashes, please open an issue.

<!-- shared:ai-disclosure -->
## AI disclosure

I have coding experience, and I use AI (Anthropic's Claude) extensively when creating my mods. All of the code is ultimately reviewed by me and tested extensively in game before I release it to the public.

— Alcar
<!-- /shared:ai-disclosure -->

<!-- shared:other-mods -->
## Other mods by Alcar

All of my Mind Over Magic mods work together and are designed to be changed in game through Mod Menu.

- **[Emergency Task Priority](https://github.com/Alcar-s-Mods/mom-emergency-task-priority)** ([Nexus Mods](https://www.nexusmods.com/mindovermagic/mods/11)): adds Emergency (!!) to Task Priority, so any task can be rushed without waking sleeping mages.
- **[Storage Manager](https://github.com/Alcar-s-Mods/mom-storage-manager)** ([Nexus Mods](https://www.nexusmods.com/mindovermagic/mods/10)): name your chests, see which are full or overallocated, and manage every chest and item from one Storage window.
- **[Mod Menu](https://github.com/Alcar-s-Mods/mom-mod-menu)** ([Nexus Mods](https://www.nexusmods.com/mindovermagic/mods/8)): change any mod's settings in game, from a new Mods tab in the game's Settings window.
<!-- /shared:other-mods -->

<!-- shared:credits-license -->
## Credits and license

Made by **Alcar**. Schedule Fix is released under the MIT license; see [LICENSE](LICENSE).

This is an unofficial fan mod. It is not made, endorsed or supported by Sparkypants or Klei, and is not affiliated with them. Mind Over Magic belongs to its owners. This repository contains no game files.
<!-- /shared:credits-license -->
