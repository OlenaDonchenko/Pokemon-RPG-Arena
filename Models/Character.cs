namespace Models;

public abstract class Character
{
    public string Name { get; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public bool IsAlive => Health > 0;

    protected Character(string name, int maxHealth)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }
        if (maxHealth <= 0)
        {
            throw new ArgumentException(nameof(maxHealth));
        }
        Name = name;
        MaxHealth = maxHealth;
        Health = maxHealth;
    }


    public void TakeDamage(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException(nameof(amount));
        }
        Health = Math.Max(Health - amount, 0);
    }

    public void Heal(int amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException(nameof(amount));
        }
        Health = Math.Min(Health + amount, MaxHealth);
    }

    public abstract void Attack(Character target, Random random);
}