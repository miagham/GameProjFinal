# Bloom | Postmortem

## Did I finish the game?

Yes. I played all three gardens with the obstacles and burrow in place. The part that changed most was the end of a level. In my sketch, the flower counter was the main goal. In the finished game, collecting the last flower opens a route home and the clock keeps running. That gives the player a reason to look for the burrow before picking up the last flower.

## Scope and time

The proposal allowed a week of preparation and three production stages. I kept the three gardens, timer, hearts, score and three enemy patterns. The original idea of restoring parts of the garden as flowers were collected changed to a flower counter and an unlocking burrow. I reused one lawn and varied its layout to leave time for collision, sound and settings.

The proof of concept and vertical slice logs are dated December 10 and 13. That left a shorter stretch for final testing than the proposed weekly schedule. If I planned it again, I would prototype the exit alongside flower collection, make the first playable ZIP earlier and reserve the last day for testing on another Windows computer. The remaining work I would like to do is improve animations.

## Class diagram

![Bloom UML class diagram](Bloom-UML.png)

Arrows show dependencies. A filled diamond indicates ownership. A hollow triangle indicates inheritance or interface implementation. Dashed arrows to the movement interface show implementations. The diagram groups the main gameplay and menu relationships and omits framework drawing details.

## Dependencies and responsibilities

Game1 selects the game state, advances the timer and coordinates level changes. It registers Player, FlowerManager, EnemyManager, ObstacleManager and Burrow as MonoGame drawable components. Calling the framework update during play lets each component handle its work. Drawing continues while settings are open so the garden stays visible behind the menu.

Player asks a collision function whether a proposed position is blocked. Game1 connects that function to ObstacleManager. This let me change the garden layout without rewriting the bunny's movement. FlowerManager and Burrow also accept placement checks so they can avoid occupied areas.

EnemyManager creates the enemies and checks damage. Each Enemy delegates its movement to an IMovementStrategy. The bee patrols, the wasp follows the bunny and the beetle moves diagonally. The shared enemy code can use the same damage rules for all three.

HUD displays the current run. MenuManager draws menus. AudioManager plays the sounds, AudioSettings stores the preferences, and HighScoreManager keeps the best score. I used local files so the game can save without an account. The Windows build depends on .NET, MonoGame, DirectX 12 and the compiled Content folder. A missing font and later a missing gear taught me to check both the source assets and the packaged output.

## What worked and what I would change

The movement strategies worked well. A new enemy can reuse the existing collision handling. The biggest issue is that Game1 handles state changes, mouse input, keyboard input and some sound decisions. I would move settings input and shared button positions into one settings controller.

## Reuse and maintenance

I rate reuse 3 out of 5. My estimate by responsibility is 50% Bloomspecific rules and layouts, 30% MonoGame or Windows integration and 20% reusable logic such as score storage, settings and movement patterns.  A port would still need replacements for MonoGame rectangles, vectors, input and drawing.

| Change | What I would edit |
|---|---|
| New enemy | Add a strategy, register its texture and spawn rules, then test damage and facing. |
| New pickup | Update FlowerManager, add the effect and audio, and update the HUD where needed. A shared pickup definition would reduce repetition. |
| New level | Update LevelManager and ObstacleManager. Verify the flower count fits the available spawn positions and the burrow is reachable. |
| Weapon | This would be a larger change because Bloom is about evasion. It would need input, projectiles and new collision rules. |

## Review priorities

The original five flower requirement is repeated in FlowerManager.Reset. I would have LevelManager supply that value for every level. Menu positions also assume a 1280 by 720 window. I would add repeatable tests for spawn clearance, reset after a loss and the last-second case where reaching the burrow and running out of time happen together. Currently the loss check runs first.
