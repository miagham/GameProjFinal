# Bloom - Developer Log

## Proof of Concept (POC)
December 13, 2026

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
I checkedthat player movement, flower collection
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