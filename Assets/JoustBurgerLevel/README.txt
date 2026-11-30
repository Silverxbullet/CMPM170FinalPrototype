# CMPM170FinalPrototype — Skewer & Serve

Unity **6.6.4 (6000.6.4f1)**, Universal 2D / URP **17.6.0**.

Open `Assets/JoustBurgerLevel/Scenes/Arena_Level.unity` and press **Play**.
Everything is connected in the saved scene; no generation or Inspector setup is needed.

## Goal

Skewer individual layers from moving enemy burgers. Collect them in the order
shown at the top right, starting with the bottom bun. Walk your player's BODY
into either green side counter to deliver the layers. Both counters feed the
same designated burger, which assembles on the plate in the lower center.

You can deliver the full burger at once or correctly ordered portions over
multiple trips. Only a complete match for the next portion is accepted. A bad
batch stays on the spear and does not change the order's progress. Every required
layer must be delivered before the level-complete message appears.

## Controls

| Control | Action |
| --- | --- |
| A/D or Left/Right arrows | Move |
| Space (tap repeatedly) | Jump/flap, including in midair |
| Mouse | Aim the spear |
| Touch a layer with the arrow tip | Automatically skewer that exact layer |
| Left click | Briefly extend/thrust the spear |
| Q | Discard the most recently collected layer |
| C | Empty the spear |
| R | Restart with a newly randomized order |

The cargo panel lists collection/delivery order. On the spear, the first layer
sits closest to the player's hand and newer layers stack toward the tip. The
spear holds eight layers. Body collisions with enemies cost health; using the
tip from a distance is safer. Screen wrapping remains enabled at the side edges.

## Ingredients and randomization

| Ingredient | Color |
| --- | --- |
| Bottom/top bun | Tan |
| Lettuce | Green |
| Cheese | Yellow |
| Meat | Brown |
| Onion | Purple |
| Tomato | Red |

The order is a randomized 4–6 layer burger. Enemy stacks are randomized 4–7 layer
burgers. Both always start with a bottom bun and end with a top bun, with only
fillings in between. Lists and checks consistently run bottom-to-top.

Enemy filling order and extra fillings vary. New enemies include enough of the
remaining required fillings (including duplicates) to keep the order achievable.
There are at most six enemies; the spawner refreshes a depleted supply when
needed. The order stays fixed until completion/restart. Completion stops movement
and further spawning; R begins a fresh round.

## Integration notes

- `BurgerSpear`: mouse aiming, cargo, actual-layer pickup and thrust.
- `SpearTipCollector`: routes the tip's 2D trigger contacts to the spear.
- `CharacterBase.TryRemoveLayer`: atomically removes the contacted layer, blocks
  double collection, and closes the gap in the enemy's stack.
- `BurgerSubmitCollider`: both existing `TrySubmitOrder(...)` overloads remain;
  walking into a counter calls submission automatically. The GameObject overload's
  inverted `TryGetComponent` condition has been fixed.
- `OrderManager`: randomized order, atomic partial/full delivery, progress and win.
- `BurgerOrderShower`: colored requirement panel, marked NEXT and DONE.
- `BurgerAssemblyDisplay`: builds the designated burger after accepted deliveries.
- `BurgerRecipeRules` / `BurgerOrderProgress`: testable recipe and delivery rules.
- `LayerType`: original serialized IDs retained (top bun 0, bottom bun 1, meat 2).
- The static `Arena_Level.prefab` is still the reusable environment. Launch the
  saved **scene** for the fully wired gameplay prototype.

All ingredient ScriptableObjects, colors, sprites, spawn references, spear
components, submission triggers, and UI references are already assigned. World
previews, carried layers and assembled layers do not act as physical obstacles.

## Checks

Compiled and executed the shared recipe/delivery rules: **140,162 assertions
passed across 10,000 randomized orders/enemy recipes**. Checked every C# file's
syntax, serialized scene/prefab references, local asset links and metadata.

In Unity, run **Tools > Burger Prototype > Check Recipe and Delivery Rules** to
repeat the same rules checks. The wrapping checks remain available under
Tools > Prototype Final Project.

**Unity Editor is unavailable in the creation environment.** A full Unity import,
Play Mode test, and build have not been run here. Before merging, check in Play:

1. The order preview and enemy stacks show the seven correctly colored layers.
2. The mouse turns the arrow; the tip collects the exact layer it touches.
3. Cargo follows the spear and the cargo panel agrees with its collection order.
4. A correct partial batch delivers at either side; a wrong batch stays unchanged.
5. Deliver the final top bun: the designated burger completes and the win appears.
6. Q/C recover from mistakes; R resets cargo, health, progress and random recipes.
7. Body collisions damage the player; side wrapping still works.

Commit `Assets/`, `Packages/`, `ProjectSettings/`, and the existing `.gitignore`.
Include `.meta` files. Keep generated Library/Temp/Logs/build folders out of Git.
