namespace Models;

public class Blastoise : Character
{
    public Blastoise() : base("Blastoise", 180)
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
        Console.WriteLine($"{Name} attacks {target.Name} with a water attack!");
        Console.WriteLine($"{target.Name} receives {damage} damage.");
    }
}