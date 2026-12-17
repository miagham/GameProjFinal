# Bloom - Developer Log

## Proof of Concept (POC)
December 10, 2026

### Development Goals
The goal of this stage was to create a playable version
of Bloom that demonstrates the main game mechanics.

### Features Implemented
- Player movement using WASD and arrow keys.
- Screen boundaries.
- Five collectible flowers.
- Two moving enemies.
- Collision detection.
- Three lives and temporary protection after damage.
- A 60-second countdown timer.
- Scoring system.
- Win, lose and restart functionality.

### Design Decisions
I used MonoGame and C# because I was familiar with them
from previous classes. I separated the game into
different classes to make the code easier to manage
and expand.

- Game1 manages game states and the timer.
- Player manages movement and boundaries.
- FlowerManager manages collectibles and scoring.
- EnemyManager manages enemy movement, collisions
  and player lives.

I used DrawableGameComponent to allow each component
to manage its own updates and drawing.

### Testing
I checked that player movement, flower collection
and scoring worked correctly. The Release build
worked successfully.

### Technical Debt
- Colored squares are temporary placeholders for sprites.
- Game information is displayed in the window title.
- Flower positions are currently hardcoded.
- Enemy behavior is limited to horizontal movement.
- Player health is currently managed by EnemyManager.
- Only one level is implemented.

### Design Questions
- How can enemy difficulty increase without making
  the game frustrating?
- How should randomized flower placement be handled?
- How can different enemy movement patterns share
  reusable code?

### Next Steps
During the Vertical Slice, I plan to implement additional
levels, different enemy behaviors, randomized collectibles,
power-ups, game menus and an on-screen user interface.

## Vertical Slice (VS)
December 13, 2026

### Development Goals
The goal of the Vertical Slice was to implement the
remaining gameplay systems from my original proposal
and create a playable version of Bloom with all three
levels.

### Features Implemented
- Three levels with increasing difficulty.
- Randomized flower placement.
- Golden flowers worth 50 bonus points.
- Shield power-ups with five seconds of protection.
- Three enemy types with different movement behaviors.
- Persistent high scores.
- Character and collectible sprites.
- Garden background.
- On-screen scoreboard with lives, timer and score.
- Main menu, pause, level completion, victory and
  game-over screens.

### Design Decisions
I implemented the Strategy Design Pattern to manage
different enemy movement behaviors. Each enemy uses
the IMovementStrategy interface, allowing movement
behaviors to be changed or expanded independently.

- BeeMovement handles horizontal patrols.
- WaspMovement handles chasing the player.
- BeetleMovement handles diagonal movement and bouncing.

I also created separate classes for managing levels,
high scores, menus and the HUD. This helped maintain
separation of concerns and made the project easier
to organize.

I chose randomized flower placement and saved high
scores to encourage replayability.

### Testing
I tested all three levels and confirmed that the
following features worked correctly:

- Starting the game from the main menu.
- Pausing and resuming gameplay.
- Progressing between levels.
- Winning after completing all three levels.
- Losing when time or lives run out.
- Restarting the game.
- Returning to the main menu.
- Saving and restoring high scores.

### Issues Encountered
The game initially failed to load the scoreboard font
because the asset filename did not match the name
referenced in the code. I corrected the filename and
rebuilt the content successfully.

### Technical Debt
- Some menu text appears slightly blurry.
- Collectibles can spawn underneath enemies.
- Character animations are limited.
- Sound effects and music have not been implemented.
- Some screen positions and dimensions are hardcoded.
- EnemyManager still manages player health.

### Design Questions
- Would additional visual feedback improve gameplay?
- Is the difficulty balanced across all three levels?
- How can the user interface better match the pixel art?

### Next Steps
For the final build, I plan to improve the visual
presentation, add audio, refine gameplay, clean up
the code and complete the final documentation.

## Final Build (FB)

December 13–17, 2026

### What changed and why

Collecting the last pink flower used to end a level immediately. I wanted the player to make one more decision while the clock was running. Now the last flower unlocks the burrow. The HUD tells the player to find their way home. A player can head straight there or risk another trip across the garden for the golden flower.

I wanted the garden to feel open. I used two to six obstacles instead of building a tight maze. The burrow and pickups change positions. The game chooses the obstacles first, then the burrow, then the pickups. This lets each step avoid the objects already placed. The player gets a collision function from Game1 and doesn't need to know which texture represents a solid object. Bees and wasps now turn with their movement, and the beetle rotates as well.

### Sound and controls

The garden loop and separate effects give feedback for pickups, damage, level completion and end screens. I chose a clickable gear because it just makes the most sense. The panel has separate music and effects sliders, mute buttons and a Save & Close button. AudioSettings stores preferences locally.

### Testing and fixes

- I played through all three levels after adding obstacles and the burrow.
- Clicking the seetings icon initially hid it without showing the panel. Draw still ran the regular menu switch. I added a separate settings drawing path and confirmed the panel appeared over the garden.
- The settings panel displayed both channels muted. The release checks include reopening the game to verify the saved values.

### Technical debt and open questions

- MenuManager draws the sliders and Game1 repeats their coordinates for mouse input. Moving the buttons in only one place could break clicks. I would share a single set of rectangles.
- EnemyManager still owns lives. A separate health component would make it easier to add hazards unrelated to enemies.
- The pickup generator throws an exception if it runs out of safe positions. I would validate the available positions before adding denser layouts.