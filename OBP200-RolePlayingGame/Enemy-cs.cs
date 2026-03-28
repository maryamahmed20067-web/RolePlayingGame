namespace OBP200_RolePlayingGame;

public class Enemy : Character
{
    public int XpReward { get; set; }
    public int GoldReward { get; set; }

    public override int DealDamage()
    {
        return Attack;
    }
}