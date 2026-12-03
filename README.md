# Zombie TD Game

## Game Overview
Defend your base against waves of zombies. Build and upgrade towers using the resources you are given. Don’t let zombies in, and survive 5 waves to win. 

## How to Run
* Engine & version used: Unity 6000.0.75f1
* Run Zombie TD Game.exe in the /Build folder, or download and extract the build from https://github.com/jeedns/BWD/releases/latest
* Wave 0 starts in a Defend phase, has a pre-built tower, and basic enemies to introduce the gameplay mechanics.
* During the building phase, click on a tower to inspect and upgrade it. The right mouse button can also close the inspect window. Select and build available towers. Towers can’t overlap each other and can’t be placed within the minions' path or outside of the level’s boundary.
* Click on the ready button when finished building to start the defend phase.

## Technical Decisions
Game State and Phases:
* TowerDefenseGameState owns the current phase. Phase changes are broadcast through the EventPhaseChange.

Waves:
* Wave enemies spawn with the WaveEnemyTracker component attached to notify the WaveHandler when they are destroyed.
* Waves spawn in batches. Each batch has an initial delay before spawning and an interval delay between spawns.
* The ScriptableObject is used to save the wave batches for easier manipulation.

Modular Components and Interfaces:
* Gameplay systems such as the health system, team system, targeting system, and valuables are made out of components and interfaces to make them reusable.

## What I Would Do With More Time
* Pause and main menu implementation.
* Fix ineffective wave spawn system containing large arrays of enemy prefabs.
* Game balancing and more gameplay content. Implement more tower types, enemy types, and player-sided minions.

## Known Issues
Bugs & Flaws:
* Sprite order when multiple sprites occupy the same position (Dragging preview buildings over minions and other buildings, minions passing through each other).
* Cancelled pause system and main menu.