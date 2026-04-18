# Bevo: The Rivalry Run

Bevo: The Rivalry Run is a MonoGame maze game where the player controls Bevo, collects footballs, dodges rival mascots, and uses power-ups to turn the chase around.

## How to Run

1. Install the .NET SDK that can build `net9.0` projects.
2. Open a terminal in this project folder:

   ```bash
   cd monogame_bevo_pacman
   ```

3. Restore and build the project:

   ```bash
   dotnet restore
   dotnet build
   ```

4. Start the game:

   ```bash
   dotnet run
   ```

You can also open `monogame_bevo_pacman.sln` in an IDE that supports C#/.NET projects and run the `monogame_bevo_pacman` project from there.

## Controls

- `Enter` or `Space`: start the game from the start screen, or restart after winning/losing.
- `W`, `A`, `S`, `D`: move Bevo.
- Arrow keys: move Bevo.
- `P`: pause or resume during gameplay.
- `Escape`: quit the game.

## Goal

Collect every football on the field while avoiding OU and A&M rivals. Power-ups make the rivals vulnerable for a short time. When rivals are vulnerable, touching one scores bonus points and sends that rival back to its spawn point.

## Scoring

- Football: 10 points
- Power-up pickup: 50 points
- Vulnerable rival: 200 points

## Win And Lose Conditions

You win by collecting every football in the maze. You lose when Bevo runs out of lives after touching non-vulnerable rivals.
