# Pokémon RPG Arena

## Project Overview

Pokémon RPG Arena is a console-based battle game developed in C# using .NET.

The game allows players to build a Pokémon team, fight against an enemy team, use attacks, and activate special abilities.

Each Pokémon has its own health points and attack damage. Some Pokémon can also use special abilities, such as healing teammates.

The project demonstrates object-oriented programming concepts, including inheritance, abstraction, polymorphism, and interfaces.

## Features

- Pokémon Teams: Create player and enemy teams with different Pokémon characters.
- Turn-Based Battles: Take turns attacking between the player and enemy teams.
- Attack System: Each Pokémon has its own random attack damage.
- Special Abilities: Use special abilities through the `IHealer` interface.
- Healing System: Chansey can restore 30 HP to a teammate.
- Health System: Track current and maximum health points (HP).
- Battle Status: Display the health status of both teams during the battle.
- Input Validation: Validate user input using `int.TryParse()` and `string.IsNullOrWhiteSpace()`.
- Game Menu: Choose between attacking, using a special ability, viewing status, or exiting the game.
- Win/Loss Conditions: The battle ends when one team is defeated.

## Technologies

- **Programming Language:** C#
- **Framework:** .NET 10
- **Development Environment:** Visual Studio Code
- **Version Control:** Git and GitHub
- **Diagramming:** Mermaid UML

### C# Concepts Used

- Object-Oriented Programming (OOP)
- Classes and Objects
- Abstract Classes
- Inheritance
- Polymorphism
- Interfaces
- Encapsulation
- Collections (`List<T>`)
- LINQ (`Where()`, `ToList()`)
- Exception Handling
- Random Number Generation
- Input Validation

## Project Structure

```text
PokemonRpgArena/
│
├── Models/
│   ├── Character.cs
│   ├── Pikachu.cs
│   ├── Charizard.cs
│   ├── Blastoise.cs
│   └── Chansey.cs
│
├── Interfaces/
│   └── IHealer.cs
│
├── Services/
│   └── BattleManager.cs
│
├── Program.cs
├── PokemonRpgArena.csproj
├── UML.mmd
└── README.md
```

### Folder Description

- **Models:** Contains the abstract Character class and Pokémon character classes.
- **Interfaces:** Contains the `IHealer` interface for special healing abilities.
- **Services:** Contains the `BattleManager` class, which manages the battle logic.
- **Program.cs:** The application entry point, where teams are created and the battle starts.
- **UML.mmd:** Contains the UML class diagram.

## UML Class Diagram

The following diagram illustrates the project architecture, including the abstract Character class, Pokémon subclasses, the IHealer interface, and the BattleManager service.

```mermaid
classDiagram
    class Character {
        <<abstract>>
        +string Name
        +int Health
        +int MaxHealth
        +bool IsAlive
        #Character(string name, int maxHealth)
        +TakeDamage(int amount) void
        +Heal(int amount) void
        +Attack(Character target, Random random)* void
    }

    class Pikachu
    class Charizard
    class Blastoise
    class Chansey

    class IHealer {
        <<interface>>
        +Heal(Character target) void
    }

    class BattleManager {
        -List~Character~ playerTeam
        -List~Character~ enemyTeam
        -Random random
        -bool isRunning
        +StartBattle() void
        -PlayerTurn() void
        -ShowMenu() int
        -PlayerAttack() void
        -PlayerSpecialAbility() void
        -EnemyTurn() void
        -ShowStatus() void
        -IsTeamDefeated(List~Character~ team) bool
    }

    Character <|-- Pikachu
    Character <|-- Charizard
    Character <|-- Blastoise
    Character <|-- Chansey
    Chansey ..|> IHealer
    BattleManager o-- Character
    BattleManager ..> IHealer
```

## How to Run

### Prerequisites

- .NET 10 SDK or later
- Visual Studio Code or another C# development environment

### Installation

1. Clone the repository:

```bash
git clone MY_REPOSITORY_URL
```

2. Navigate to the project directory:

```bash
cd PokemonRpgArena
```

3. Build the project:

```bash
dotnet build
```

4. Run the application:

```bash
dotnet run
```

## How to Play

1. Start the application using `dotnet run`.
2. View the player and enemy teams with their current HP.
3. Choose an action from the game menu:
   - **1. Attack:** Select one of your Pokémon and an enemy target to attack.
   - **2. Special Ability:** Select Chansey to heal one of your teammates.
   - **3. Show Status:** Display the current health of both teams.
   - **4. Exit:** Leave the game.

4. Follow the on-screen instructions and enter the requested numbers.
5. Continue taking turns until one team is defeated or you exit the game.

### Battle Rules

- Each Pokémon has its own maximum health and attack damage.
- Attack damage is generated randomly.
- Chansey can restore up to 30 HP to a teammate.
- A Pokémon cannot participate in battle when its HP reaches 0.
- The battle ends when all Pokémon on one team are defeated.
