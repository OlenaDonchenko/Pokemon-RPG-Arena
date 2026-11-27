using Models;
using Services;

Console.WriteLine("Welcome to Pokemon RPG Arena!");

List<Character> playerTeam = new()
{
    new Pikachu(),
    new Chansey()
};

List<Character> enemyTeam = new()
{
    new Blastoise(),
    new Charizard()
};

BattleManager battleManager = new BattleManager(playerTeam, enemyTeam);

battleManager.StartBattle();