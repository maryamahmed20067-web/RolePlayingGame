namespace OBP200_RolePlayingGame;

public abstract class Character
    {
        public string Name { get; set; }
        public int Health { get; private set; }
        public int Attack { get; protected set; }
        public int Defense { get; protected set; }
        
        public abstract int DealDamage();
        
        public void TakeDamage(int dmg)
        {
            Health = Math.Max(0, Health - dmg);
        }

        public void SetHealth(int health)
        {
            Health = health;
        }
    }