using Interfaces;

namespace Models;

public class Chansey : Character, IHealer
{
    public Chansey() : base("Chansey", 120)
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
            throw new InvalidOperationException($"{Name} is not alive and cannot heal.");
        }
        if (!target.IsAlive)
        {
            throw new InvalidOperationException($"{target.Name} is already defeated and cannot be healed.");
        }
        if (random == null)
        {
            throw new ArgumentNullException(nameof(random));
        }

        int damage = random.Next(3, 9);
        target.TakeDamage(damage);
        Console.WriteLine($"{Name} attacks {target.Name}.");
        Console.WriteLine($"{target.Name} receives {damage} damage.");
    }

    public void Heal(Character target)
    {
        if (target == null)
        {
            throw new ArgumentNullException(nameof(target));
        }
        if (!IsAlive)
        {
            throw new InvalidOperationException($"{Name} is not alive and cannot heal.");
        }
        if (!target.IsAlive)
        {
            throw new InvalidOperationException($"{target.Name} is already defeated and cannot be healed.");
        }

        int healAmount = 30;
        target.Heal(healAmount);
        Console.WriteLine($"{Name} heals {target.Name}.");
        Console.WriteLine($"{target.Name} recovered {healAmount} health.");
    }
}