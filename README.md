## Keyrings {.tabset}

### Overview

![banner](https://i.imgur.com/utowWh0.png)

#### Every map key, one case, one slot each.

**Keyrings** is a key-storage mod for SPT. It adds a **Master Keyrings Case**, a unique-slot keyring for every raid map, and a **Master Keycard Holder**. Empty slots stay visible, so a missing key or card is easy to spot and can be `linked search` on the flea.

The case, rings, and holder are sold separetly, and they come empty.

---

#### About

Open the **Master Keyrings Case** (a 3x2 item) to see a unique slot for each keyring, categorized per map, and one slot for the master keycard holder, which houses all the keycards in the game. Under the double row of keyrings and holder, sits an 8x5 overflow grid for spare keys, modded keys, keycards, money, coins, and dogtags.

The empty case, rings, and holder are banned from the flea. They are sold at LL1 as barters by the trader that I personally thought fits the best on a lore basis.

#### Features

- Master Keyrings Case cloned from the vanilla key case, same 3x2 size, with a dedicated unique slot for every map keyring and the master keycard holder.
- Map keyrings for Factory, Customs, Woods, Shoreline, Interchange, Reserve, Labs, Lighthouse, Streets, Ground Zero, Labyrinth, and Terminal. Each ring uses the custom `keyring.bundle` model that is packaged with the mod and has a unique slot for every matching vanilla key of the respective map.
- Ohter keyring to act as catch-all for all the non-map specific keys.
- Master Keycard Holder with a unique slot for every keycard.
- Overflow grid that accepts spare keys, modded keys, keycards, money, coins, and dogtags.
- Linked search on an empty keyring or holder slot filters the flea to that slot's key or keycard. You can also just linked search the whole keyring or holder itself and you will get all linked keys/cards.
- The keyrings and keycard holder are Flea Banned, and the way to get them is through trader barters available at LL1. Each keyring and the holder cost goods worth about 2,000,000₽. The master case costs goods worth about 5,000,000₽. (these values are derived from Fums' BetterFlea. Thanks!)

![ingame](https://i.imgur.com/SvqtAnl.png)

> **Current release — v1.0.0**
>
> This is the first release. The case layout, unique slots, flea blacklist, and trader barters are in place.

{.is-info}

---

### Compatibility

Keyrings adds new items. Vanilla keys, keycards, the vanilla key case, and the vanilla key tool stay as they are.

The new case, rings, and holder are allowed in containers that already accept keys or key cases, including the vanilla key case and key tool.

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

Buy the empty case from Jaeger, then buy the rings and holder from the traders below. Put each ring in its matching case pocket. Open a ring or the holder to see which keys and cards you still need. Linked search on an empty slot opens the flea filtered to that key or card.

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

**Master Keyrings Case** — about 5,002,056₽

- 1 Key tool
- 1 Red Rebel ice pick
- 1 Graphics card
- 1 LEDX Skin Transilluminator
- 1 Intelligence folder

**Master Keycard Holder** — about 2,026,306₽

- 1 TerraGroup Labs keycard (Green)
- 1 TerraGroup "Blue Folders" materials
- 1 TerraGroup Labs keycard (Yellow)
- 1 Intelligence folder
- 1 TerraGroup Labs access keycard

**Factory Keyring** — about 1,982,123₽

- 1 Graphics card
- 1 Metal fuel tank
- 2 Expeditionary fuel tank
- 1 6-STEN-140-M military battery
- 2 Fuel conditioner

**Customs Keyring** — about 1,986,166₽

- 1 Graphics card
- 2 Intelligence folder
- 1 Folder of reports for Skier
- 1 Bottle of Fierce Hatchling moonshine
- 2 Slim diary

**Woods Keyring** — about 2,006,870₽

- 1 Red Rebel ice pick
- 2 Bottle of Fierce Hatchling moonshine
- 2 Expeditionary fuel tank
- 1 Topographic survey maps

**Shoreline Keyring** — about 1,969,436₽

- 2 LEDX Skin Transilluminator
- 1 Portable defibrillator
- 1 Ibuprofen painkillers
- 1 Surv12 field surgical kit
- 1 Ophthalmoscope
- 1 Grizzly medical kit
- 1 CMS surgical kit

**Interchange Keyring** — about 1,984,682₽

- 1 Graphics card
- 1 Ultralink satellite communication module
- 1 VPX Flash Storage Module
- 1 Tetriz portable game console
- 1 SAS drive
- 1 SSD drive
- 1 Broken GPhone X smartphone
- 1 Portable Powerbank

**Reserve Keyring** — about 2,006,111₽

- 1 Graphics card
- 2 6-STEN-140-M military battery
- 1 Phased array element
- 1 Military COFDM Wireless Signal Transmitter
- 1 Military power filter
- 1 Iridium military thermal vision module
- 1 Military cable

**Labs Keyring** — about 1,989,646₽

- 1 TerraGroup Labs keycard (Blue)
- 1 TerraGroup "Blue Folders" materials
- 1 SSD with TerraGroup evidence
- 1 VPX Flash Storage Module
- 1 Tetriz portable game console
- 1 Military flash drive
- 1 Virtex programmable processor
- 1 UHF RFID Reader
- 1 SAS drive
- 1 Secure Flash drive

**Lighthouse Keyring** — about 2,009,802₽

- 1 Graphics card
- 1 Ultralink satellite communication module
- 1 Canister with purified water
- 1 Military COFDM Wireless Signal Transmitter
- 1 Water filter
- 1 Iridium military thermal vision module
- 1 Geiger-Muller counter
- 1 Military cable

**Streets Keyring** — about 2,011,574₽

- 1 Graphics card
- 1 TerraGroup "Blue Folders" materials
- 1 Intelligence folder
- 1 Bronze lion figurine
- 1 Chain with Prokill medallion

**Ground Zero Keyring** — about 1,999,391₽

- 1 Graphics card
- 1 Metal fuel tank
- 1 Bottle of Fierce Hatchling moonshine
- 1 Expeditionary fuel tank
- 1 Hand drill
- 1 Electric motor
- 1 Toolset
- 1 Power supply unit
- 1 Car battery

**Labyrinth Keyring** — about 1,998,928₽

- 1 Red Rebel ice pick
- 1 UVSR Taiga-1 survival machete
- 1 Expeditionary fuel tank

**Terminal Keyring** — about 2,002,305₽

- 1 Graphics card
- 2 Metal fuel tank
- 1 Special 40-degree fuel
- 1 Expeditionary fuel tank

**Other Keyring** — about 1,978,286₽

- 1 Graphics card
- 1 Keycard holder case
- 1 Tetriz portable game console
- 1 SAS drive

### FAQ

**Does anything change the moment I install it?**

The next server start adds the empty case, rings, and holder, bans them from the flea, and puts the barters on the traders. Your existing keys stay where they are until you move them.

**Are the case, rings, and holder sold filled?**

No. Every offer is empty. You fill the unique slots yourself.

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
