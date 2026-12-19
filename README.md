# Apocalyptic Cafe 

**Course:** [Game Design & Development / DMVR504] | **Instructor:** [Dr. Arafa Taher] | **Engine:** Unity 6 | **Platform:** PC (keyboard)

**Team:** Mohamed Zouhir Kazan, Nadeen Ahmed, Malak Ahmed, Umar Amin Tolba, Mahmoud Hesham Abdelraheim

A cafe simulator at the end of the world: farm coffee beans and fruit, serve survivors, shoot the zombies that
scare customers away. 5 days, an upgrade shop, 3 zombie types, music, sound effects, particles and animation.

**Controls:** WASD move | E interact (harvest / serve) | SPACE shoot | Esc pause | R restart level

## Setup (about 5 minutes)

### New project (recommended for a first test)
1. Unity Hub > **New project** > 3D template (URP or Built-in) with **Unity 6** (2022.3 LTS or newer also works).
2. Menu **Window > TextMeshPro > Import TMP Essential Resources > Import**.
3. Copy the **Assets** folder from this package: {https://drive.google.com/file/d/1Fku8xtnGkZsujIqHVRvRgAx0-Tm_w_Xu/view?usp=sharing} into the new project folder (merge, overwrite if asked). Wait for compiling to finish. The Console must show **no red errors**.
4. Click the new top menu **Cafe > Build Everything (one click)** and confirm. Wait for the progress bar.
5. The **MainMenu** scene opens. Press **Play**.

Run the builder again at any time to regenerate the materials, prefabs, animations, effects and scenes.

## What gets built
| Generated | Where |
|---|---|
| 4 scenes: MainMenu, Gameplay, Win, Lose (added to Build Settings) | `Assets/Scenes` |
| Materials (colours) | `Assets/Materials` |
| Prefabs: Player, Customer, Zombie_Normal / Fast / Tank, Bullet, Plot_Coffee, Plot_Fruit, Counter, Tree, Rock, Crate, Tombstone, AudioManager, UICanvas, FloatingLabel, 4 particle effects | `Assets/Prefabs` |
| Animator controllers + animation clips (Walker, Zombie, Crop) | `Assets/Animation` |
| TextMeshPro font assets (Heading_SDF, Body_SDF) | `Assets/Fonts` |

## How to play
1. Harvest coffee beans (brown plants) and fruit (red plants) with **E**. Carry limit starts at 3.
2. Customers show their order: Coffee = 1 bean ($4), Fruit Juice = 1 fruit ($4), Fruit Latte = 1 bean + 1 fruit ($9).
   Their label turns **green** when you can serve them. Press **E** at the counter.
3. Zombies drain reputation while they stand at the cafe. Face them and hold **SPACE**.
4. Serve enough customers before reputation hits 0 or the day timer runs out. Spend coins in the **Upgrade Shop** between days.

| Day | Serve | Time | Customers every | Zombies start / every | Zombie mix |
|---|---|---|---|---|---|
| 1 | 6 | 3:00 | 12 s | 30 s / 16 s | Normal |
| 2 | 8 | 3:20 | 11 s | 25 s / 14 s | + Fast |
| 3 | 10 | 3:40 | 10 s | 20 s / 12 s | + Fast, Tank |
| 4 | 12 | 4:00 | 9 s | 18 s / 11 s | more Fast, Tank |
| 5 | 14 | 4:20 | 8 s | 15 s / 10 s | most Fast, Tank |

Upgrades (3 levels each): **Faster Plants** (-15% regrow time per level), **Bigger Bag** (+1 carry per level), **Stronger Gun** (-15% cooldown per level, level 3 deals double damage).
Zombies: **Normal** (3 HP), **Fast** (2 HP, quick), **Tank** (9 HP, slow, drains 4 reputation/s).

## Where each team part lives
| Part | Files |
|---|---|
| **1 Scenes + Game Manager** | `Game.cs` (GameState enum Menu/Playing/Paused/Won/Lost, pause, transitions), `Progress.cs` (SceneNames, data between scenes), scenes built by `Editor/Builder.cs` |
| **2 UI + feedback** | `UI/Scripts/*` (UIBridge, UIHud, UIManager, UIResult, UIShop, UIShopRow, UIButtonFX, UIKeys), `Editor/UIBuilder.cs`, TextMeshPro fonts |
| **3 Levels + shop logic** | `Progress.cs` (Levels, LevelData, upgrades), `Spawner.cs`, `Station.cs` (grow multiplier), `Player.cs` (fire rate), `Zombie.cs` stats |
| **4 Physics + prefabs** | `Bullet.cs` (trigger collider + Rigidbody, `OnTriggerEnter`), 3 zombie prefabs, reusable prefabs built in `Editor/BuilderAssets.cs` |
| **5 Audio + particles + animation** | `AudioManager.cs`, `FxManager.cs`, `Assets/Audio/*.wav`, `Assets/Models/*.obj`, animation + particle generation in `Editor/BuilderAssets.cs` |

## Rebalancing without coding
* Open `Assets/Scripts/Progress.cs` > `Levels.All`: every number per day (customers, patience, timers, zombie mix).
* Upgrade prices: `Progress.UpgradeBaseCost`. Zombie stats: open a `Zombie_*` prefab and edit the Zombie component.
* Volume: `AudioManager` prefab.

## Replace the placeholder art/audio
* Real low-poly models (for example free CC0 packs from Kenney.nl or Quaternius.com): import them, open a prefab (Player, Customer, Zombie_*), add the model under `Model` and untick the primitive meshes. Credit them in `LICENSES.txt`.
* Audio: replace any `.wav` in `Assets/Audio` with a file of the same name.

## Troubleshooting
| Problem | Fix |
|---|---|
| No **Cafe** menu | Compile errors: fix the red Console errors, make sure old script folders were deleted (Option B). |
| "TextMeshPro is not set up" | Window > TextMeshPro > Import TMP Essential Resources. |
| Duplicate class errors (`Zombie`, `Customer`...) | Old scripts are still in the project: delete the old folders (Option B step 1). |
| Pink objects | Materials were created for another render pipeline: run Cafe > Build Everything again. |
| Buttons do nothing | Select the EventSystem and press "Replace with InputSystemUIInputModule". |
| Text shows as squares | Delete `Assets/Fonts/Heading_SDF.asset` and `Body_SDF.asset` and run the builder again. |
| Any other red error | Copy the exact Console text. |

## Credits and references
- All code and primitive-shape visuals in this repository were created by our team.
- Design framework: Hunicke, R., LeBlanc, M., and Zubek, R. (2004). *MDA: A Formal Approach to Game Design and Game Research.*
- Inspiration (ideas only, nothing copied): Overcooked, Plants vs. Zombies, Stardew Valley, Cook, Serve, Delicious!
- (Bungee by David Jonathan Ross, Nunito by Vernon Adams, both SIL Open Font License).
