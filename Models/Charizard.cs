namespace Models;

public class Charizard : Character
{
    public Charizard() : base("Charizard", 150)
    {
    }

    public override void Attack(Character target, Random random)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }
        if (!IsAlive)
        {
            throw new InvalidOperationException($"{Name} is not alive and cannot attack.");
        }
        if (!target.IsAlive)
        {
            throw new InvalidOperationException($"{target.Name} is already defeated.");
        }

        int damage = random.Next(7, 15);
        target.TakeDamage(damage);
        Console.WriteLine($"{Name} attacks {target.Name} with a fire attack!");
        Console.WriteLine($"{target.Name} receives {damage} damage.");
    }
}