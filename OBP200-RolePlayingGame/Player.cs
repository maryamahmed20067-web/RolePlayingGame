namespace OBP200_RolePlayingGame;

public class Player : Character, IHealable  
{
    public string CharacterClass { get; set; }
    public int MaxHealth { get; set; }
    public int Gold { get; set; }
    public int Experience { get; set; }
    public int Level { get; set; }
    public int Potions { get; set; }
    public List<string> Inventory { get; set; } = new();

    public override int DealDamage()
    {
        return Attack + 2;
    }

    public void Heal(int amount)
    {
        Health = Math.Min(Health + amount, MaxHealth);
    }
    
}