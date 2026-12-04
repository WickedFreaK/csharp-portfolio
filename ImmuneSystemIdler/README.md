# Immune System Idler

A small 2D simulation prototype built in Unity with C#. I wanted to explore how independently acting units with relatively simple behaviour could create a larger, self-running system. The concept is loosely based on the human immune response.

This repository contains the C# scripts rather than the complete Unity project.

## How the simulation works

The playfield is populated with healthy tissue cells at runtime. An infection starts in randomly selected cells and spreads to neighbouring cells over time. Three types of autonomous immune cells respond to it:

- **T cells** move between tissue cells, respond to nearby infections and scan cells to identify and tag infected ones.
- **Killer cells** seek out tagged cells and turn them into debris.
- **Cleaner cells** remove debris, which otherwise remains infectious at a reduced rate.

The player can introduce infections, spawn immune cells, observe the simulation through live counters and restart it.

## Implementation

- **Procedural cell placement:** Instead of using a tilemap, I generate positions within an irregular `PolygonCollider2D`, checking the map boundary and maintaining a minimum distance between cells.
- **Infection propagation:** Each infected cell runs its own coroutine with a randomised spread interval. Newly infected cells start spreading independently.
- **Autonomous behaviour:** Immune cells use state-based logic, proximity detection, target selection and physics-based movement to carry out their respective tasks.
- **Shared spatial search:** I moved the radius-search logic into `MapManager` so infection and immune cells could reuse the same method. It uses `Physics2D.OverlapCircleAll`, filters cells by their state and sorts the results by distance from the requesting unit.
- **Configuration and feedback:** Movement speeds, detection ranges, infection intervals and other parameters are configurable through the Unity Inspector. The simulation also includes visual and audio feedback for cell actions and state changes.

## How I worked on it

Although I had previous experience with C# and Unity, this was my first substantial experiment with Unity's 2D systems. My main interest was implementing autonomous behaviour and seeing how the different systems interact without continuous player input.

I used ChatGPT to brainstorm mechanics, discuss implementation approaches, learn unfamiliar Unity APIs and debug specific problems while writing the game logic.