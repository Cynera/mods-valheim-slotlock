# SlotLock

Lock individual inventory items so **Stack Items** never puts them in a chest.

You keep your pickaxe, hammer, food and portal wood exactly where you put them, and
still get to mash the stack button on every chest in the base.

## Usage

**Hold `Left Alt` and left-click an item** to lock or unlock it. Locked items get a
gold frame. The lock follows the item when you move or
upgrade it and is saved with the item when you log out, store it in a chest, or drop it.

Splitting a locked stack keeps both parts locked. If either stack is locked when you
merge them, the combined stack is locked.

Protected items are ignored by:

- the **Stack Items** button in the chest window
- the **hover-a-chest and press the stack key** shortcut
- **ValheimPlus AutoStack**, including its sweep across every nearby chest

Everything else still works normally — you can move locked items by hand,
equip them, drop them, and Take All is unaffected.

## Compatibility

Client-side only. **It does not need to be installed on the server**, and it does not
need to match between players. Item locks are stored in Valheim's item data and carry
over if another player with SlotLock takes the item.

Tested alongside ValheimPlus 0.10.1.1 with `[AutoStack] enabled = true`.

SlotLock hooks `Inventory.StackAll` with a prefix and a finalizer, and deliberately does
**not** use a transpiler there, because ValheimPlus transpiles that same method. Its
prefix runs at `Priority.First` so ValheimPlus' "stacked N items" count stays correct.

If you use **QuickStackStore**, you probably don't need this — its favouriting feature
covers the same ground and more. SlotLock exists to be a small, single-purpose
alternative that stays out of ValheimPlus' way.

## Configuration

`BepInEx/config/cynera.SlotLock.cfg`

| Setting | Default | What it does |
| --- | --- | --- |
| `ToggleModifier` | `LeftAlt` | Hold this and left-click an item to lock it |
| `ProtectHotbarRow` | `false` | Protect items while they are in the hotbar row |
| `ShowOverlay` | `true` | Draw the frame on protected inventory items |
| `OverlayColor` | gold | Colour of that frame |
| `VerboseLogging` | `false` | Log each withheld item |

### Upgrading from slot locks

On your first load with item locks, any items currently in your previously locked
slots are marked. Empty slots are skipped. The old slot file is kept for rollback.

### Upgrading from 1.0.0

1.0.1 renamed the plugin GUID, and BepInEx names a config file after the GUID, so the
settings file moved from `introvertedcats.slotlock.cfg` to `cynera.SlotLock.cfg`. The
mod carries your settings across the first time it loads and removes the old file; there
is nothing to do by hand. Your locked slots are unaffected — they were never stored under
the GUID.

## Known limitations

- Lock frames appear in your player inventory.

## Source

<https://github.com/Cynera/mods-valheim-slotlock>

Please join the Discussions if you have questions or bugs!

Issues and pull requests welcome.

## License

MIT.
