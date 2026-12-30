## Keyrings {.tabset}

### Overview

![banner](https://i.imgur.com/utowWh0.png)

#### Every map key, one case, one slot each.

**Keyrings** is a key-storage mod for SPT. It adds a **Master Keyrings Case**, a unique-slot keyring for every raid map, and a **Master Keycard Holder**. Empty slots stay visible, so a missing key or card is easy to spot and can be `linked search` on the flea.

The case, rings, and holder are sold separetly, and they come empty.

---

#### About

Open the **Master Keyrings Case** (a 3x2 item) to see a unique slot for each keyring, categorized per map, and one slot for the master keycard holder, which houses all the keycards in the game. Under that double row sits a third row with four wallet and currency pockets and three dogtag pockets. Below that is an 8x4 overflow grid for spare keys, modded keys, keycards, money, coins, dogtags, and Barter items > Valuables. Empty unique slots show a faded item icon so the pocket type is easy to read.

The empty case, rings, and holder are banned from the flea. They are sold at LL1 as barters by the trader that I personally thought fits the best on a lore basis.

#### Features

- Master Keyrings Case cloned from the vanilla key case, same 3x2 size, with a dedicated unique slot for every map keyring and the master keycard holder.
- Map keyrings for Factory, Customs, Woods, Shoreline, Interchange, Reserve, Labs, Lighthouse, Streets, Ground Zero, Labyrinth, and Terminal. Each ring uses the custom `keyring.bundle` model that is packaged with the mod and has a unique slot for every matching vanilla key of the respective map.
- Ohter keyring to act as catch-all for all the non-map specific keys.
- Master Keycard Holder with a unique slot for every keycard.
- Four wallet and currency pockets that accept money and wallets. Place RUB, EUR, USD, GP, or a wallet yourself and use the vanilla item label to mark each pocket.
- Three dogtag pockets that accept dogtags and dogtag cases. Sort USEC, BEAR, BD, or other tags the same way, with vanilla item labels.
- Empty unique slots show a faded vanilla item icon for the keyring, holder, wallet, or dogtag that belongs there.
- Overflow grid that accepts spare keys, modded keys, keycards, money, coins, dogtags, and every Barter items > Valuables item, including the Lega Medal.
- Linked search on an empty keyring or holder slot filters the flea to that slot's key or keycard. You can also just linked search the whole keyring or holder itself and you will get all linked keys/cards.
- The keyrings and keycard holder are Flea Banned, and the way to get them is through trader barters available at LL1. Each keyring and the holder cost goods worth about 800,000₽. The master case costs goods worth about 2,000,000₽. (these values are derived from Fums' BetterFlea. Thanks!)

![ingame](https://i.imgur.com/tyP1X1P.gif)

> **Current release — v1.2.1**
>
> Fixed bot rigs and pockets spawning empty. The overflow grid still accepts every Barter items > Valuables item, including the Lega Medal.

{.is-info}

---

### Compatibility

Keyrings adds new items. Vanilla keys, keycards, the vanilla key case, and the vanilla key tool stay as they are.

The new case, rings, and holder are allowed in containers that already accept keys or key cases, including the vanilla key case and key tool. Containers that already accept every item, such as rigs, pockets, and backpacks, keep their original filters.

A modded mechanical key is sorted onto a map ring when its name or description matches that map. Keys that do not match go on the Other keyring. The Other keyring and the master keycard holder only get unique slots for items already in the database when Keyrings loads. Extra modded keys and keycards can still go in the overflow grid.

> Keyrings does not change vanilla key prices, quests, or another mod's progression. Handbook prices on the new items match the barter totals.

{.is-success}

### Requirements

| Dependency | Version | Purpose |
| --- | --- | --- |
| SPT | ~5.0 | Server, item templates, traders, and the flea |
| BepInEx | SPT 5.0 client | Loads `Keyrings.Client.dll` for the case window and linked search |

### Installation

1. Download the provided release `.zip`.
2. Place the files in your root SPT folder, that is where `BepInEx` and `SPT_Runtime` are located.

> The server creates the items, slots, flea blacklist, and trader offers. The client plugin lays out the case window and rewrites linked search on empty slots. Install both.

{.is-warning}

### Getting started

Buy the empty case from Jaeger, then buy the rings and holder from the traders below. Put each ring in its matching case pocket. Use the third row for wallets, currencies, and dogtags, and label those pockets yourself. Spare keys, money, coins, dogtags, and valuables such as the Lega Medal go in the overflow grid. Open a ring or the holder to see which keys and cards you still need. Linked search on an empty slot opens the flea filtered to that key or card.

| Trader | Items |
| --- | --- |
| Jaeger | Master Keyrings Case, Woods Keyring, Labyrinth Keyring |
| Peacekeeper | Master Keycard Holder, Lighthouse Keyring, Terminal Keyring |
| Prapor | Factory Keyring, Reserve Keyring, Ground Zero Keyring |
| Skier | Customs Keyring, Streets Keyring |
| Therapist | Shoreline Keyring |
| Ragman | Interchange Keyring |
| Mechanic | Labs Keyring, Other Keyring |

Barter totals use BetterFlea last prices from 2026-12-29. Flea prices move, so the live value of a trade can drift from these numbers.

**Master Keyrings Case** — about 2,002,078₽

- 1 Graphics card
- 1 LEDX Skin Transilluminator
- 1 Intelligence folder

**Master Keycard Holder** — about 826,347₽

- 1 TerraGroup "Blue Folders" materials
- 1 Intelligence folder
- 1 Tetriz portable game console
- 1 SAS drive

**Factory Keyring** — about 818,873₽

- 1 Metal fuel tank
- 2 Expeditionary fuel tank
- 1 6-STEN-140-M military battery
- 2 Fuel conditioner

**Customs Keyring** — about 815,179₽

- 1 TerraGroup "Blue Folders" materials
- 2 Intelligence folder

**Woods Keyring** — about 796,267₽

- 1 Metal fuel tank
- 1 6-STEN-140-M military battery
- 1 GreenBat lithium battery
- 1 Expeditionary fuel tank
- 1 Topographic survey maps

**Shoreline Keyring** — about 808,551₽

- 1 LEDX Skin Transilluminator
- 1 Ophthalmoscope
- 1 Bottle of saline solution

**Interchange Keyring** — about 831,333₽

- 1 Phased array element
- 1 Intelligence folder
- 1 GreenBat lithium battery
- 1 VPX Flash Storage Module
- 1 Tetriz portable game console
- 1 SAS drive
- 1 SSD drive

**Reserve Keyring** — about 807,149₽

- 2 6-STEN-140-M military battery
- 1 Phased array element
- 1 Military COFDM Wireless Signal Transmitter
- 1 Military power filter
- 1 Iridium military thermal vision module

**Labs Keyring** — about 825,172₽

- 1 TerraGroup "Blue Folders" materials
- 1 Intelligence folder
- 1 Military flash drive
- 1 SAS drive

**Lighthouse Keyring** — about 811,029₽

- 1 Metal fuel tank
- 1 6-STEN-140-M military battery
- 1 Military COFDM Wireless Signal Transmitter
- 1 Water filter
- 1 Iridium military thermal vision module
- 1 Geiger-Muller counter
- 1 Military cable

**Streets Keyring** — about 821,692₽

- 1 TerraGroup "Blue Folders" materials
- 1 Intelligence folder
- 1 Bronze lion figurine
- 1 SAS drive

**Ground Zero Keyring** — about 821,142₽

- 1 Metal fuel tank
- 1 Expeditionary fuel tank
- 1 GreenBat lithium battery
- 1 Electric drill
- 1 Hand drill
- 1 Electric motor
- 1 Toolset
- 1 Power supply unit

**Labyrinth Keyring** — about 804,079₽

- 1 FP-100 filter absorber
- 1 Metal fuel tank
- 1 Expeditionary fuel tank
- 1 Water filter
- 1 Topographic survey maps

**Terminal Keyring** — about 794,355₽

- 2 Metal fuel tank
- 1 Special 40-degree fuel
- 1 Water filter

**Other Keyring** — about 791,033₽

- 1 TerraGroup "Blue Folders" materials
- 1 VPX Flash Storage Module
- 1 Tetriz portable game console
- 1 SAS drive

### FAQ

**Does anything change the moment I install it?**

The next server start adds the empty case, rings, and holder, bans them from the flea, and puts the barters on the traders. Your existing keys stay where they are until you move them.

**Are the case, rings, and holder sold filled?**

No. Every offer is empty. You fill the unique slots yourself.

**What goes in the wallet and dogtag pockets?**

Each wallet pocket accepts money and wallets. Each dogtag pocket accepts dogtags and dogtag cases. The case does not assign RUB, EUR, USD, GP, USEC, BEAR, or BD for you. Put the items where you want them and use the vanilla item label to mark the pocket.

**Can I sell them on the flea?**

No. They are blacklisted.

**Why does linked search on an empty slot show the key instead of the keyring?**

That is the intended search. An empty unique slot filters the flea to the key or keycard that belongs in that slot.

**Why is a modded key missing from its map ring?**

The Other keyring and the master keycard holder only get unique slots for items already loaded when Keyrings starts. A key or card added later can still go in the overflow grid.

**Can I remove Keyrings mid-profile?**

Take the case, rings, holder, and any keys stored in them out of the profile first, then stop the server and the game, then remove `SPT_Runtime/user/mods/Keyrings/` and `BepInEx/plugins/Keyrings/`. The next start loads the database without those items. SPT 5.0 has introduced the ability to remove mods and holding the custom items in a 'void' per-se where the next time you bring back the mod, your items are sent back to you through mail.

**Why this instead of Gilded Key Storage?**

Currently, Gilded Key Storage doesn't properly distribute the keys on a per-map basis, having instead three keyrings with mixed maps. Its a personal preference, really. I feel like my approach does a better job at organizaing your keys.

**Why this instead of Keymaster?**

Keymaster is built specifically on the concept of automatically managing what keys you have with you at all times per the map you chose for your next raid. Frankly, I find that a bit invasive and prefer to have total manual control, or if I damn wish so, to have all my keys on me regardless if I need them for the current map or not.

**Why this instead of KeycardPouch**

I tried KeycardPouch, but it being a dedicated space in my gear screen with collapsible tabs didn't feel good to me, it didn't feel natural, and I didn't enjoy the workflow of it. I am mostly familiar with how Gilded Key Storage did things, but I have grown a bit tired of how poorly it handles organization though.

### Credits & License

#### Credits

**Dark** — Design and development.

**stfuaahil** — Original keyring model and textures. The models and textures used for the custom `keyring.bundle` comes from [Keys](https://sketchfab.com/3d-models/keys-2dbcae14689b42ba9b55912d8be15326) on Sketchfab. Those assets are free 3D assets under [CC Attribution](https://creativecommons.org/licenses/by/4.0/).

---

#### License

The Keyrings code is **All Rights Reserved**.

The keyring model and textures are **not** original work of this mod. They remain under **CC Attribution 4.0**, with credit to [stfuaahil](https://sketchfab.com/stfuaahil). See [LICENSE](LICENSE).

{.endtabset}
