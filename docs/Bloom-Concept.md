# Bloom
**Game Programming Final Project · Concept presentation · 3–5 minutes**

2D arcade adventure for Windows, built with C# and MonoGame

## The last flower

Imagine you have one heart left, six seconds on the clock, and one flower to collect. A bee is flying straight across your path. Do you wait for it to pass or try to squeeze around it?

That’s the moment I want to build my game around. In Bloom, you play as a little white bunny with a pink bow. Your goal is to bring three gardens back to life before time runs out. I want the garden to look peaceful, even when the last few seconds get stressful.

## How to play

You move around a single screen with WASD or the arrow keys. You collect flowers by touching them. Each one adds points and makes another section of the garden bloom. You can see how close you are to finishing just by looking at the garden.

You start with three hearts. Touching an enemy costs one heart, and you get a brief moment of protection to move away. If you lose your last heart or the timer reaches zero, the game ends. You can restart from the first garden with a fresh timer, three hearts and zero points.

## How the challenge changes

In the first garden, a bee flies back and forth. You can watch its pattern and decide when to cross. In the second garden, a wasp follows you. You might have to lead it away from a flower and circle back. The last garden adds a beetle that bounces diagonally off the edges.

I plan to use the Strategy pattern for these enemies. They can share the same collision rules while each has its own way of moving. That also lets me change how the wasp follows the bunny without changing the bee’s patrol.

## Why play again?

Collecting all the regular flowers in the third garden wins the game. Golden flowers are optional. If one appears near a bee, you get to decide whether the extra points are worth risking a heart. A temporary shield can make that detour safer.

Flower positions change each time you play, so the fastest route changes too. The game saves your best score so you have a reason to come back after your first win.

## What I’ll build and test

My proof of concept will be one garden with a bunny, flowers and a patrolling bee. I’ll test whether movement feels responsive and whether a single hit takes away exactly one heart.

For the vertical slice, I’ll connect all three gardens, add the timer, scoring, shield and menus, and test winning, losing and restarting. For the final build, I’ll tune the difficulty, polish the artwork and sound, and check that the high score survives closing and reopening the game.

My question for the class is whether a golden flower would be more tempting if it gave you extra time instead of points.

## Sample Game Screen and Concept Art

![Bloom Gameplay Sketch](BloomSketch.jpeg)

This hand-drawn sketch illustrates the proposed layout
for Level 1 of Bloom, including the player, enemies,
collectibles and user interface.

## Gameplay flow

```mermaid
flowchart TD
    A[Start game] --> B[Collect flowers and dodge enemies]
    B --> C{Out of time or hearts?}
    C -->|Yes| D[Game over]
    C -->|No| E{All regular flowers collected?}
    E -->|No| B
    E -->|Yes| F{Third garden?}
    F -->|No| G[Next garden] --> B
    F -->|Yes| H[Victory]
    H --> I[Show score and best score]
    D --> I
    I -->|Restart| A
```
