# SlotLock

Lock individual inventory slots so **Stack Items** never puts them in a chest.

You keep your pickaxe, hammer, food and portal wood exactly where you put them, and
still get to mash the stack button on every chest in the base.

## Usage

**Hold `Left Alt` and left-click a slot** to lock or unlock it. A gold padlock appears
over the lower-right of the item icon, or in the same spot on an empty locked slot.

Locked slots are ignored by:

- the **Stack Items** button in the chest window
- the **hover-a-chest and press the stack key** shortcut
- **ValheimPlus AutoStack**, including its sweep across every nearby chest

Everything else still works normally — you can drag items out of a locked slot by hand,
equip them, drop them, and Take All is unaffected.

## Compatibility

Client-side only. **It does not need to be installed on the server**, and it does not
need to match between players — lock whichever slots you like, your friends lock theirs.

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
| `ToggleModifier` | `LeftAlt` | Hold this and left-click a slot to lock it |
| `ProtectHotbarRow` | `false` | Treat the entire hotbar row as locked |
| `ShowOverlay` | `true` | Show the lock indicator on locked slots |
| `OverlayStyle` | `Icon` | Use the padlock badge (`Icon`) or the original frame (`Border`) |
| `OverlayColor` | gold | Colour of the `Border` overlay |
| `OverlayThickness` | `3` | Thickness of the `Border` overlay in pixels |
| `VerboseLogging` | `false` | Log each withheld item |

Which slots you locked is saved per character, in
`BepInEx/config/SlotLock/<character>_<id>.txt`. Deleting that file clears your locks.

### Upgrading from 1.0.0

1.0.1 renamed the plugin GUID, and BepInEx names a config file after the GUID, so the
settings file moved from `introvertedcats.slotlock.cfg` to `cynera.SlotLock.cfg`. The
mod carries your settings across the first time it loads and removes the old file; there
is nothing to do by hand. Your locked slots are unaffected — they were never stored under
the GUID.

## Known limitations

- Lock indicators appear only in the inventory screen.
- Locks are per character, not per world.

## Source

<https://github.com/Cynera/mods-valheim-slotlock>

Please join the Discussions if you have questions or bugs!

Issues and pull requests welcome.

## License

MIT.
