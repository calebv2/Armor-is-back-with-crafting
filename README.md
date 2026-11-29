# :shield: Player Armor 0.10.43 for A Township Tale

Nine obtainable full armor sets, standalone helmets, 35 crafting recipes, and a dedicated Armor Workshop. Each set has seven pieces, and you can mix pieces from different sets.

## Download and install

| Package | DLL | Where to install |
| --- | --- | --- |
| Combined (`PlayerArmor-0.10.43.zip`) | `PlayerArmor.dll` | Shared `Mods` folder, server, or PC client |
| Server (`PlayerArmor-0.10.43-Server.zip`) | `PlayerArmor.Server.dll` | Server `Mods` folder |
| Client (`PlayerArmor-0.10.43-Client.zip`) | `PlayerArmor.Client.dll` | PC client `Mods` folder |

1. Install MelonLoader and SyncLib on the server and each PC client. This release was built with SyncLib 1.1.1.
2. Choose one build per `Mods` folder. When switching builds, remove the previous Player Armor DLL from that folder.
3. Copy the DLL from the ZIP's `Mods` folder into the corresponding `Mods` folder. The Combined build detects the process type automatically.
4. Restart the server and clients. Keep your existing world save, `armor.json`, and `recipe-history.json`.

Version 0.10.43 applies the new ratings to crafted gear with saved plate or wedge materials. It upgrades stock balance values in older server configurations and backs up the previous configuration. Existing equipped and stored armor keeps its original prefab identity and condition percentage.

Version 0.10.38 fits body cosmetics under equipped armor. It uses compatible native fitted meshes where available. Other garments taper under the plates using the character's skin as a clearance boundary, with their original colors, patterns, and joints. Removing a piece restores the original garment shape in that area. The PC client applies the fit to the player and Equipment dummy.

Version 0.10.42 fixes stretched head cosmetics when wearing a helmet. Head cosmetics use the original mesh or a compatible compact mesh authored by the game. A cosmetic without a compact mesh can still clip through some helmets.

Version 0.10.41 presses body cosmetics along the local skin surface normal. It uses the game's current garment mesh and limits how much neighboring vertices can separate, so sleeves and hems retain their shape as the player moves.

Version 0.10.40 supports crafting and per-plate metal colors with Sallet Helmet add-on 1.0.1. Install the separate add-on alongside Player Armor on the server and PC client.

Version 0.10.37 gives the Armor Recipe Book a blue leather cover with a gold cuirass emblem. It opens at page 1 of the learned recipes, including on existing workshop lecterns. The server applies protection from its equipped armor inventory even during a client handshake or timeout. Equipped chest armor covers explosions and area damage that arrive without a body location. Phantom armor uses fewer render triangles, the workshop uses simpler floor collision, and the stand draws its wooden frame as one mesh.

Version 0.10.36 aligns the full Phantom set and both Forgeguard gauntlets on house and workshop armor stands. Pieces already on display use the corrected positions when the stand loads.

Version 0.10.35 updates the existing Phantom set. The hoodless helmet has recessed black eyes and a torn crest. Each gauntlet runs from the forearm to the knuckles, with jointed plates that follow the fingers as you grip. Already-owned pieces use the new models when the PC client updates.

Version 0.10.30 repairs existing Armor Recipe Books on load and opens them at page 1. Each learned armor piece appears once, using the current recipe. Unlocks from previous recipe versions carry forward automatically.

Version 0.10.29 caches armor attachment points and sends fewer updates while players are idle. Install the update on both the server and PC clients to get all of the performance changes.

Version 0.10.28 restores the Equipment dummy's skin and clothing colors after the menu's opening animation. For this fix, update the DLL on the PC client and relaunch the game.

Version 0.10.25 restores existing armor visibility when a new PC client joins a 0.10.17 server. The client loads the armor advertised by that server and keeps the existing prefab IDs. Install the PC client update and reconnect to restore the visuals.

Version 0.10.27 preserves the hue of bright alloys such as Electrum and reads the material profile from the equipped pickup. Existing pieces with a saved material profile use the updated colors when viewed by the new client.

The armor-wheel dummy shows a durability percentage and condition bar for each equipped piece. The display refreshes with server armor state and disappears when the dummy closes.

## :hammer_pick: Craftable at the Armor Workshop

- **Forgeguard** — 65% melee damage reduction · 75% projectile damage reduction · 500 base durability per piece · 24 base weight per set. Heavy forged plates, a raised collar, layered shoulder and waist plates, and articulated gauntlets. A full set reduces walking and running speed by 30%. Each equipped piece contributes to that penalty; taking it off removes its contribution. Uses medium square metal plates and buckles.

- **Iron** — 35% protection with Iron plates · 250 base durability per piece · 14 base weight per set. Uses forged medium square metal plates and buckles.
- **Hebios** — 31% protection with Iron plates · 250 base durability per piece · 10 base weight per set. Uses forged medium square metal plates and leather straps. Dyed straps keep their color.
- **Leather** — 18% damage reduction · 125 durability per piece · 6 weight per set. The rolls set the panel colors, and the strips set the strap colors. Compatible Repair Shops discount leather armor quotes by 20%, rounded up to a whole coin.
- **Woodland** — Uses woodcut wedges and rope. Each panel takes on the color of its wood. Mixed woods keep their individual colors, and the piece averages the durability, protection, and weight of its wedges.

The Woodland Helmet uses three woodcut wedges and one rope clump. Each group of bucket staves takes on the color of its wedge. The iron bands are part of the helmet model.

### Woodland stats using one wood throughout

| Wood | Melee | Blunt melee | Projectiles | Durability per piece | Full-set weight |
| --- | ---: | ---: | ---: | ---: | ---: |
| Birch | 14% | 19% | 10% | 100 | 6.5 |
| Oak | 22% | 27% | 18% | 125 | 8 |
| Walnut | 30% | 35% | 25% | 150 | 8.5 |
| Redwood | 38% | 43% | 33% | 175 | 7.5 |
| Ash | 45% | 50% | 40% | 200 | 9 |

## :evergreen_tree: Found in the world

- **Mushroom Warden** — 18% damage reduction · 125 durability per piece · 5 weight per set. The cuirass gives 28% splash protection by default. World loot chests have a 10% chance to add one random piece when stocked or restocked, if a compatible slot is free.
- **Wyrm** — 20% damage reduction · 125 durability per piece · 9 weight per set. Takes 20% less durability wear from creature melee. Each regular Wyrm kill has a **5% chance (1 in 20)** to drop one random piece.
- **Crystal Wyrm** — 40% damage reduction · 250 durability per piece · 9 weight per set. Takes 20% less durability wear from projectiles. Each Crystal Wyrm kill has a **5% chance (1 in 20)** to drop one random piece. Trial Wyrms roll from the pool for their matching variant.
- **Fire Wyrm** — 60% damage reduction · 287.5 durability per piece · 9 weight per set. The cuirass blocks 35% of the fire blast and burn damage from Extended Televator’s Fire Wyrms. Each Fire Wyrm kill has a **1% chance (1 in 100)** to drop one random piece.
- **Newsboy Cap** — Cosmetic headwear · 0.5 item weight. World loot chests have a **1% chance (1 in 100)** to add a cap when stocked or restocked if a compatible slot is free.
- **Bucket Helmet** — 18% damage reduction · 125 durability · 1.5 item weight. World loot chests have a separate **1% chance (1 in 100)** to add a helmet when stocked or restocked if a compatible slot is free.
- **Spriggull Helmet** — 18% damage reduction · 125 durability · 1.5 item weight. Each Spriggull kill has a **1% chance (1 in 100)** to drop one helmet.
- **Cauldron Helmet** — 18% damage reduction · 125 durability · 1.5 item weight. It has its own **1% chance (1 in 100)** on world chest stock or restock when a compatible slot is free.

**Phantom is retired from drops and admin spawning.** Players can still wear, repair, trade, and display existing pieces.

## :crossed_swords: Protection, wear, and weight

The piece covering the area hit reduces eligible slashing, piercing, blunt, and explosive damage. Chest armor covers explosions and area damage that reach the player without a specific hit location. Protection applies per hit without stacking across your outfit. Falls, hunger, poison, and environmental fire bypass armor.

By default, each point of damage absorbed costs one point of durability. At zero durability, the piece stops protecting until repaired. Held, stored, and worn armor count toward ATT’s normal load, which can affect climbing. Chest pieces weigh the most.

**Iron, Hebios, Forgeguard, and the optional Sallet** average the ratings of their plates for melee and projectile protection. Weight and durability multipliers are averaged separately. Gold starts at 15%. With the top configured metal, Iron and Sallet reach 65%, Hebios reaches 55%, and Forgeguard reaches 90%. Forgeguard’s movement penalty is separate from the native item-weight system.

Older pieces without a saved material palette keep their original appearance.

### Full-set weight by metal

Each total covers all seven pieces with every plate made from the same standard ATT metal. The table runs from lightest to heaviest.

| Plate metal | Iron set weight | Hebios set weight |
| --- | ---: | ---: |
| Mythril | 10.50 | 7.50 |
| Copper | 11.90 | 8.50 |
| Iron | 14.00 | 10.00 |
| Red Iron | 16.80 | 12.00 |
| Palladium | 17.50 | 12.50 |
| Silver | 21.00 | 15.00 |
| Electrum | 22.40 | 16.00 |
| Viridium | 24.50 | 17.50 |
| Gold | 42.00 | 30.00 |
| Valyan | 42.00 | 30.00 |

## :hammer: Taking armor apart

1. Remove the recipe page and clear any active project from an Armor Workshop bench.
2. Hold one loose armor piece over the empty bench and release it.
3. The outermost ingredient comes loose first. Use a chisel and hammer to free the rest, working inward.

Pieces with a saved recipe record return their original ingredients, including mixed woods, mixed metals, and dyed leather. Older pieces may use recipe defaults where material details are missing.

## :person_standing: Equipping, displaying, and repairing

- **Equip** through the **Equipment** dummy in your quick wheel or at the matching point on your body. Wait for the ring to turn green, then release.
- **Remove** armor by gripping the equipped piece on the dummy with an empty hand and pulling away.
- **Display** armor on an armor stand. Release each piece against its matching support and grip it to take it back.
- **Repair** damaged armor at the Repair Shop on servers with the compatible mod.

Equipped armor stows with your belongings during the Climbing Tower’s Spirit mode and returns when you leave.

## :book: The Armor Workshop

Three armor workbenches, four display stands, a table with a lockbox, and a dedicated Armor Recipe Book on the central lectern. The book opens to page 1 and groups learned recipes in Iron, Leather, Woodland, Hebios, and Forgeguard order. Each set runs from helmet to tassets. An administrator can place a workshop with `ATT_ArmorWorkshop`.

## Server settings

Server settings live in `UserData/PlayerArmor/armor.json`. The release ZIP includes [ExampleArmor.json](ExampleArmor.json), which shows how to configure armor stats, wood multipliers, recipes, and Mushroom Warden chest odds.

Fire Wyrm pieces use 60% base protection. When a Fire Wyrm entry is missing, its durability defaults to 115% of the matching Crystal Wyrm piece.

`metalMaterials` lets a server define ratings for standard or custom metal. Use the stable material hash or the physical material name and enter protection ratings as fractions. Unlisted metals use the configured base protection. `woodMaterials` defines Woodland durability, protection, and weight multipliers.

To troubleshoot armor combat or crafting, create an empty `UserData/PlayerArmor/diagnostics.enabled` file for the game instance you want to trace, then restart it. Delete the file and restart to turn detailed tracing off again. Combat hit traces are written on the server. Crafting traces are available on both the server and PC client.

If you are upgrading from before 0.10.11, the server halves maximum durability values in schema 1 or 2 once and backs up the previous settings as `armor.json.pre-durability-halving.bak`. Existing pieces keep their current condition percentage.

## Build from source

Use Windows with a local A Township Tale PC installation, MelonLoader with its `net35` assemblies, SyncLib 1.1.1, and Unity 2020.3.23f1’s Roslyn C# compiler. The repository includes the runtime source and prebuilt Unity art bundles used by the mod.

From the repository root in PowerShell, run the build with your game directory.

```powershell
.\src\Build-Windows.ps1 -GamePath 'D:\Games\A Township Tale'
```

If Unity is installed outside the default Unity Hub path, pass the path to `csc.exe` with `-CompilerPath`. The build writes the combined `PlayerArmor.dll` to `src/bin/`. Use the same DLL for the server and PC clients.

## Admin spawn commands

Replace `PLAYER` with the in-game username of a connected player. Run one command at a time in the server console.

### Iron armor

```text
spawn PLAYER ATT_IronArmor_Helmet
spawn PLAYER ATT_IronArmor_Cuirass
spawn PLAYER ATT_IronArmor_Pauldron_Left
spawn PLAYER ATT_IronArmor_Pauldron_Right
spawn PLAYER ATT_IronArmor_Bracer_Left
spawn PLAYER ATT_IronArmor_Bracer_Right
spawn PLAYER ATT_IronArmor_Tassets
```

### Leather armor

```text
spawn PLAYER ATT_LeatherArmor_Helmet
spawn PLAYER ATT_LeatherArmor_Cuirass
spawn PLAYER ATT_LeatherArmor_Pauldron_Left
spawn PLAYER ATT_LeatherArmor_Pauldron_Right
spawn PLAYER ATT_LeatherArmor_Bracer_Left
spawn PLAYER ATT_LeatherArmor_Bracer_Right
spawn PLAYER ATT_LeatherArmor_Tassets
```

### Woodland armor

```text
spawn PLAYER ATT_WoodlandArmor_Helmet
spawn PLAYER ATT_WoodlandArmor_Cuirass
spawn PLAYER ATT_WoodlandArmor_Pauldron_Left
spawn PLAYER ATT_WoodlandArmor_Pauldron_Right
spawn PLAYER ATT_WoodlandArmor_Bracer_Left
spawn PLAYER ATT_WoodlandArmor_Bracer_Right
spawn PLAYER ATT_WoodlandArmor_Tassets
```

### Hebios armor

```text
spawn PLAYER ATT_HebiosArmor_Helmet
spawn PLAYER ATT_HebiosArmor_Cuirass
spawn PLAYER ATT_HebiosArmor_Pauldron_Left
spawn PLAYER ATT_HebiosArmor_Pauldron_Right
spawn PLAYER ATT_HebiosArmor_Bracer_Left
spawn PLAYER ATT_HebiosArmor_Bracer_Right
spawn PLAYER ATT_HebiosArmor_Tassets
```

### Wyrm armor

```text
spawn PLAYER ATT_WyrmArmor_Helmet
spawn PLAYER ATT_WyrmArmor_Cuirass
spawn PLAYER ATT_WyrmArmor_Pauldron_Left
spawn PLAYER ATT_WyrmArmor_Pauldron_Right
spawn PLAYER ATT_WyrmArmor_Bracer_Left
spawn PLAYER ATT_WyrmArmor_Bracer_Right
spawn PLAYER ATT_WyrmArmor_Tassets
```

### Crystal Wyrm armor

```text
spawn PLAYER ATT_CrystalWyrmArmor_Helmet
spawn PLAYER ATT_CrystalWyrmArmor_Cuirass
spawn PLAYER ATT_CrystalWyrmArmor_Pauldron_Left
spawn PLAYER ATT_CrystalWyrmArmor_Pauldron_Right
spawn PLAYER ATT_CrystalWyrmArmor_Bracer_Left
spawn PLAYER ATT_CrystalWyrmArmor_Bracer_Right
spawn PLAYER ATT_CrystalWyrmArmor_Tassets
```

### Fire Wyrm armor

```text
spawn PLAYER ATT_FireWyrmArmor_Helmet
spawn PLAYER ATT_FireWyrmArmor_Cuirass
spawn PLAYER ATT_FireWyrmArmor_Pauldron_Left
spawn PLAYER ATT_FireWyrmArmor_Pauldron_Right
spawn PLAYER ATT_FireWyrmArmor_Bracer_Left
spawn PLAYER ATT_FireWyrmArmor_Bracer_Right
spawn PLAYER ATT_FireWyrmArmor_Tassets
```

### Standalone helmets

These helmets use the normal head slot. The Bucket Helmet, Newsboy Cap, and Cauldron Helmet can be found in world loot chests. Spriggulls can drop the Spriggull Helmet.

```text
spawn PLAYER ATT_Helmet_Newsboy
spawn PLAYER ATT_Helmet_Bucket
spawn PLAYER ATT_Helmet_SpriggullFull
spawn PLAYER ATT_Helmet_Cauldron
```

### Iron recipe pages

```text
spawn PLAYER ATT_ArmorRecipe_Iron_Helmet
spawn PLAYER ATT_ArmorRecipe_Iron_Cuirass
spawn PLAYER ATT_ArmorRecipe_Iron_Pauldron_Left
spawn PLAYER ATT_ArmorRecipe_Iron_Pauldron_Right
spawn PLAYER ATT_ArmorRecipe_Iron_Bracer_Left
spawn PLAYER ATT_ArmorRecipe_Iron_Bracer_Right
spawn PLAYER ATT_ArmorRecipe_Iron_Tassets
```

### Leather recipe pages

```text
spawn PLAYER ATT_ArmorRecipe_Leather_Helmet
spawn PLAYER ATT_ArmorRecipe_Leather_Cuirass
spawn PLAYER ATT_ArmorRecipe_Leather_Pauldron_Left
spawn PLAYER ATT_ArmorRecipe_Leather_Pauldron_Right
spawn PLAYER ATT_ArmorRecipe_Leather_Bracer_Left
spawn PLAYER ATT_ArmorRecipe_Leather_Bracer_Right
spawn PLAYER ATT_ArmorRecipe_Leather_Tassets
```

### Woodland recipe pages

```text
spawn PLAYER ATT_ArmorRecipe_Woodland_Helmet
spawn PLAYER ATT_ArmorRecipe_Woodland_Cuirass
spawn PLAYER ATT_ArmorRecipe_Woodland_Pauldron_Left
spawn PLAYER ATT_ArmorRecipe_Woodland_Pauldron_Right
spawn PLAYER ATT_ArmorRecipe_Woodland_Bracer_Left
spawn PLAYER ATT_ArmorRecipe_Woodland_Bracer_Right
spawn PLAYER ATT_ArmorRecipe_Woodland_Tassets
```

### Hebios recipe pages

```text
spawn PLAYER ATT_ArmorRecipe_Hebios_Helmet
spawn PLAYER ATT_ArmorRecipe_Hebios_Cuirass
spawn PLAYER ATT_ArmorRecipe_Hebios_Pauldron_Left
spawn PLAYER ATT_ArmorRecipe_Hebios_Pauldron_Right
spawn PLAYER ATT_ArmorRecipe_Hebios_Bracer_Left
spawn PLAYER ATT_ArmorRecipe_Hebios_Bracer_Right
spawn PLAYER ATT_ArmorRecipe_Hebios_Tassets
```

### Workshop and display

```text
spawn PLAYER ATT_ArmorWorkshop
spawn PLAYER ATT_ArmorCraftingTable
spawn PLAYER ATT_ArmorRecipeBook
spawn PLAYER ATT_ArmorRecipeLectern
spawn PLAYER ATT_ArmorStand
```

Mushroom Warden gear comes from world loot chests. Regular, Crystal, and Fire Wyrms each drop gear from their own set.

## Credits

Original A Township Tale game assets by Alta. The Wyrm armor restoration uses assets from [Nyx12012’s ArmorRestored](https://github.com/Nyx12012/ArmorRestored/tree/4dfa5783a09ca4113f9173275bce74cc10584dd2).
