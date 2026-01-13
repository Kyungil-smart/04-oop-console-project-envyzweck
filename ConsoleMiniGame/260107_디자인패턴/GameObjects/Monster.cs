public class Monster : GameObject
{
    public string Name { get; set; }
    public int Level { get; set; }
    public int Health { get; set; }
    public int Mana { get; set; }
    public int AttackPower { get; set; }
    
    public Monster() => Init();
    private void Init()
    {
        Symbol = "☠";
        Level = 1;
        Health = 100;
        Mana = 10;
        AttackPower = 1;
    }

    public Monster(string name)
    {
        Name = name;

        if (name == "보스")
        {
            Symbol = "☠";
            Level = 10;
            Health = 1000;
            Mana = 100;
            AttackPower = 20;
        }

        else if (name == "호랑이")
        {
            Symbol = "♞";
            Level = 3;
            Health = 300;
            Mana = 10;
            AttackPower = 2;
        }
        else
        {
            Init();
        }
        
    }

    public virtual void TakeDamage(int damage)
    {
        Health -= damage;
        if (Health <= 0)
        {
            Health = 0;
        }
            

    }

    public virtual int Attack()
    {
        return AttackPower;
    }
    
}