# Changelog

## 1.3.0 - 2026-12-31

- Avoid redundant sprite, visibility and layer changes. Handle missing item templates and slot or grid filters on inventory checks.

## 1.2.0 - 2026-12-29

### Added

- Overflow grid accepts every Barter items > Valuables handbook item, including the Lega Medal, Physical Bitcoin, figurines, and the other valuables in that category.

### Fixed

- Bot rigs and pockets spawned empty because Keyrings added its items to every container filter that already accepted all items. SPT bot generation treats a filter of only the base Item class as allow-all, and the extra IDs made that check fail. Backpacks could still fill when another mod had already cleared their filters.

## 1.1.0 - 2026-12-29

### Added

- Four wallet and currency pockets on a third row of the Master Keyrings Case. Each pocket accepts money and wallets, so RUB, EUR, USD, GP, or a wallet can be placed and labeled by hand.
- Three dogtag pockets on that same row. Each pocket accepts dogtags and dogtag cases, so USEC, BEAR, BD, or other tags can be sorted with vanilla item labels.
- Faded vanilla item icons on empty unique slots. Keyring and holder pockets show that pocket's item icon, wallet pockets show the Simple wallet icon, and dogtag pockets show the USEC dogtag icon. The icon hides when the slot is filled.

### Changed

- Overflow grid reduced from 8x5 to 8x4 to make room for the wallet and dogtag row.
- Keyring and keycard holder barters now target about 800,000₽ instead of 2,000,000₽. The master case barter now targets about 2,000,000₽ instead of 5,000,000₽.
- Barter requirements use ordinary handbook barter items. Task items, keys, weapons, and provisions are not used.

### Fixed

- Money stack values in the overflow grid were clipped depending on the slot and nearby items. Item views now keep their own layout, so the stack label can draw in full.

## 1.0.0 - 2026-12-29

First release for SPT 5.0.

### Added

- Master Keyrings Case cloned from the vanilla key case, with a dedicated pocket for every map keyring and the master keycard holder.
- Map keyrings for Factory, Customs, Woods, Shoreline, Interchange, Reserve, Labs, Lighthouse, Streets, Ground Zero, Labyrinth, Terminal, and Other. Each ring has a unique slot for every matching vanilla key.
- Master Keycard Holder with a unique slot for every keycard.
- Custom `keyring.bundle` model for the map keyrings.
- Trader offers at LL1 for the empty master case, empty keyrings, and empty keycard holder, sold by the trader that fits each item.
- Flea blacklist for the master case, every keyring, and the keycard holder.
- Client layout that places the case pockets in two rows of 7, with an 8x5 overflow grid underneath.
- Linked search on an empty keyring or holder slot filters the flea to that slot's key or keycard.

### Notes

- Trader offers are barters. Each keyring and the keycard holder cost goods worth about 2,000,000₽ on the flea. The master case costs goods worth about 5,000,000₽.
- Jaeger sells the master case, Woods keyring, and Labyrinth keyring. Peacekeeper sells the keycard holder, Lighthouse keyring, and Terminal keyring. Prapor sells Factory, Reserve, and Ground Zero. Skier sells Customs and Streets. Therapist sells Shoreline. Ragman sells Interchange. Mechanic sells Labs and Other.
- Overflow accepts spare keys, modded keys, keycards, money, coins, and dogtags.
- Other and the master keycard holder only get unique slots for items already in the database when Keyrings loads.
