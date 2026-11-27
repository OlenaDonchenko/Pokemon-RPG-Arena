using Models;
using Interfaces;
using System.Linq;

namespace Services;

public class BattleManager
{
    private readonly List<Character> playerTeam;
    private readonly List<Character> enemyTeam;
    private readonly Random random = new();
    private bool isRunning = true;

    public BattleManager(List<Character> playerTeam, List<Character> enemyTeam)
    {
        if (playerTeam == null)
        {
            throw new ArgumentNullException(nameof(playerTeam));
        }

        if (enemyTeam == null)
        {
            throw new ArgumentNullException(nameof(enemyTeam));
        }
        if (playerTeam.Count < 2)
        {
            throw new ArgumentException("Player team must have at least 2 characters.");
        }

        if (enemyTeam.Count < 2)
        {
            throw new ArgumentException("Enemy team must have at least 2 characters.");
        }
        if (!playerTeam.Any(character => character.IsAlive))
        {
            throw new ArgumentException("Player team must have at least one alive character.");
        }

        if (!enemyTeam.Any(character => character.IsAlive))
        {
            throw new ArgumentException("Enemy team must have at least one alive character.");
        }
        this.playerTeam = playerTeam;
        this.enemyTeam = enemyTeam;
    }
    public void StartBattle()
    {
        Console.WriteLine("POKEMON BATTLE!");
        ShowStatus();

        while (isRunning && !IsTeamDefeated(playerTeam) && !IsTeamDefeated(enemyTeam))
        {
            PlayerTurn();

            if (IsTeamDefeated(enemyTeam))
            {
                break;
            }

            EnemyTurn();
        }
        if (!isRunning)
        {
            Console.WriteLine("Game exited.");
            return;
        }

        if (playerTeam.Any(c => c.IsAlive))
        {
            Console.WriteLine("Player team wins!");
        }
        else
        {
            Console.WriteLine("Enemy team wins!");
        }
    }
    private void ShowStatus()
    {
        Console.WriteLine("Player Team Status:");
        foreach (Character character in playerTeam)
        {
            Console.WriteLine($"{character.Name}: {character.Health} / {character.MaxHealth} HP");
        }

        Console.WriteLine("Enemy Team Status:");
        foreach (Character character in enemyTeam)
        {
            Console.WriteLine($"{character.Name}: {character.Health} / {character.MaxHealth} HP");
        }
    }
    private bool IsTeamDefeated(List<Character> team)
    {
        return team.All(c => !c.IsAlive);
    }

    private int ShowMenu()
    {
        Console.WriteLine("\n========== POKEMON MENU ==========");
        Console.WriteLine("1. Attack");
        Console.WriteLine("2. Special Ability");
        Console.WriteLine("3. Show Status");
        Console.WriteLine("4. Exit");
        Console.Write("Choose your action: ");

        string? input = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(input))
        {
            return 0;
        }

        if (!int.TryParse(input, out int choice))
        {
            return 0;
        }

        return choice;
    }

    private void PlayerTurn()
    {
        int choice = ShowMenu();

        switch (choice)
        {
            case 1:
                PlayerAttack();
                break;

            case 2:
                PlayerSpecialAbility();
                break;

            case 3:
                ShowStatus();
                break;

            case 4:
                isRunning = false;
                Console.WriteLine("Exiting the game...");
                break;

            default:
                Console.WriteLine("Invalid choice. Please try again.");
                break;
        }
    }
    private void PlayerAttack()
    {
        List<Character> aliveCharacter = playerTeam.Where(c => c.IsAlive).ToList();
        Console.WriteLine("Choose your Pokemon:");
        for (int i = 0; i < aliveCharacter.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {aliveCharacter[i].Name} ({aliveCharacter[i].Health} / {aliveCharacter[i].MaxHealth} HP)");
        }
        Console.Write("Select your Pokemon: ");
        string? input = Console.ReadLine();
        if (!int.TryParse(input, out int selectedIndex) || selectedIndex < 1 || selectedIndex > aliveCharacter.Count)
        {
            Console.WriteLine("Invalid selection. Please try again.");
            return;
        }
        Character selectedCharacter = aliveCharacter[selectedIndex - 1];
        List<Character> aliveEnemies = enemyTeam.Where(c => c.IsAlive).ToList();
        Console.WriteLine("Choose an enemy to attack:");
        for (int i = 0; i < aliveEnemies.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {aliveEnemies[i].Name} ({aliveEnemies[i].Health} / {aliveEnemies[i].MaxHealth} HP)");
        }
        Console.Write("Select an enemy: ");
        string? targetInput = Console.ReadLine();
        if (!int.TryParse(targetInput, out int targetChoice) || targetChoice < 1 || targetChoice > aliveEnemies.Count)
        {
            Console.WriteLine("Invalid selection. Please try again.");
            return;
        }
        Character targetCharacter = aliveEnemies[targetChoice - 1];
        selectedCharacter.Attack(targetCharacter, random);
    }

    private void PlayerSpecialAbility()
    {
        // Find all alive Pokemon that can heal
        List<Character> healers = playerTeam
            .Where(c => c.IsAlive && c is IHealer)
            .ToList();

        if (healers.Count == 0)
        {
            Console.WriteLine("No Pokemon with healing ability available.");
            return;
        }

        Console.WriteLine("Choose your Pokemon with healing ability:");

        for (int i = 0; i < healers.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {healers[i].Name} - HP: {healers[i].Health}/{healers[i].MaxHealth}");
        }

        Console.Write("Select your Pokemon: ");
        string? healerInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(healerInput) ||
            !int.TryParse(healerInput, out int healerChoice) ||
            healerChoice < 1 ||
            healerChoice > healers.Count)
        {
            Console.WriteLine("Invalid selection. Please try again.");
            return;
        }

        Character selectedHealer = healers[healerChoice - 1];

        if (selectedHealer is not IHealer healer)
        {
            Console.WriteLine("This Pokemon cannot heal.");
            return;
        }

        List<Character> teammates = playerTeam
            .Where(c => c.IsAlive && c != selectedHealer)
            .ToList();

        if (teammates.Count == 0)
        {
            Console.WriteLine("No teammates available to heal.");
            return;
        }

        Console.WriteLine("Choose a teammate to heal:");

        for (int i = 0; i < teammates.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {teammates[i].Name} - HP: {teammates[i].Health}/{teammates[i].MaxHealth}");
        }

        Console.Write("Select a teammate: ");
        string? healTargetInput = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(healTargetInput) ||
            !int.TryParse(healTargetInput, out int healTargetChoice) ||
            healTargetChoice < 1 ||
            healTargetChoice > teammates.Count)
        {
            Console.WriteLine("Invalid selection. Please try again.");
            return;
        }

        Character healTargetCharacter = teammates[healTargetChoice - 1];
        healer.Heal(healTargetCharacter);
    }


    private void EnemyTurn()
    {
        List<Character> aliveEnemies = enemyTeam.Where(c => c.IsAlive).ToList();
        int enemyIndex = random.Next(aliveEnemies.Count);
        Character selectedEnemy = aliveEnemies[enemyIndex];
        List<Character> alivePlayers = playerTeam.Where(c => c.IsAlive).ToList();
        int targetIndex = random.Next(alivePlayers.Count);
        Character targetPlayer = alivePlayers[targetIndex];
        selectedEnemy.Attack(targetPlayer, random);
    }
}

