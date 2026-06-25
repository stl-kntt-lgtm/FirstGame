Console.Write("Enter your name: ");
string playerName = Console.ReadLine() ?? "";

int level = 1;
int gold = 100;
int xp = 0;
int xpToNextLevel = 100;
int hp = 50;
int maxHp = 50;
int potion = 0;
Random random = new Random();

string[] enemyNames = { "Goblin", "Slime", "Skeleton", "Wolf", "Bandit" };

int turn = 1;
while (true)
{
    Console.WriteLine("\n== Turn " + turn + " ==");
    Console.WriteLine(playerName + " - HP: " + hp + "/" + maxHp);

    string enemyName = enemyNames[random.Next(enemyNames.Length)];
    int enemyHp =  15 + level * 8 + random.Next(0, 11);
    int maxEnemyHp = enemyHp;

    Console.WriteLine("A " + enemyName + " appears! (" + enemyHp + " HP)");

    while (enemyHp > 0 && hp > 0)
    {
        Console.Write("Attack (Enter) or Flee (type 'flee'): ");
        string action = Console.ReadLine() ?? "";

        if (action.ToLower() == "flee")
        {
            int fleeChance = random.Next(1, 101);
            if (fleeChance <= 60)
            {
                Console.WriteLine("You fled Successfully!");
                break;
            }
            else
            {
                Console.WriteLine("Failed to flee!");
                int enemyDamage = random.Next(3,8) + level * 2;
                hp -= enemyDamage;
                Console.WriteLine(enemyName + " hits you for " + enemyDamage + "! (HP: " + hp + "/" + maxHp + ")");
                if (hp <= 0)
                {
                    Console.WriteLine("\nYou Have been Defeated, " + playerName + "!");
                    Console.WriteLine("Game Over. Reached Level " + level + " with " + gold + " gold.");
                    return;
                }
            }
        }
        else
        {
            int playerDamage = level * random.Next(5, 11);
            enemyHp -= playerDamage;
            if (enemyHp < 0) enemyHp = 0;
            Console.WriteLine("You hit the " + enemyName + " for " + playerDamage + "! (" + enemyHp + "/" + maxEnemyHp + " HP)");

            if (enemyHp <= 0)
            {
                Console.WriteLine("You defeated the " + enemyName + "!");
                int bonusXp = random.Next(20, 61) + level * 5;
                int bonusGold = random.Next(10, 31) + level * 3;
                xp += bonusXp;
                gold += bonusGold;
                
                int potionDropChance = random.Next(1, 101);
                if (potionDropChance <= 30)
                {
                    potion++;
                    Console.WriteLine("You found a potion! You now have " + potion + " potions.");
                }

                Console.WriteLine("Bonus: +" + bonusXp + " XP, +" + bonusGold + " Gold");
                break;
            }

            int enemyDamage = random.Next(3, 9) + level * 2;
            hp  -= enemyDamage;
            Console.WriteLine(enemyName + " hits you for " + enemyDamage + "! (HP: " + hp + "/" + maxHp + ")");
            if (hp <= 0)
            {
                Console.WriteLine("\nYou Have been Defeated, " + playerName + "!");
                Console.WriteLine("Game Over. Reached level " + level + " with " + gold + " gold.");
                return;
            }
            
            
        }

        if (hp <= 0) return;

        hp += 10;
        if (hp > maxHp) hp = maxHp;

        int earnedXp = random.Next(10, 41);
        int earnedGold = random.Next(5, 26);
        xp += earnedXp;
        gold += earnedGold;
        Console.WriteLine("You gained " + earnedXp + " XP and " + earnedGold + " gold.");

        if (xp >= xpToNextLevel)
        {
            level++;
            xp -= xpToNextLevel;
            maxHp += 10;
            Console.WriteLine("Level Up! You're now level " + level + "! Max Hp increased!");
        }
        else
        {
            int needed = xpToNextLevel - xp;
            Console.WriteLine(needed + " XP until next Level.");
        }

        Console.WriteLine("Level: " + level + " | HP: " + hp + "/" + maxHp + " | Gold: " + gold + " | XP: " + xp + " / " + xpToNextLevel);


    Console.Write("\nType 'quit' to exit, or press Enter for another turn: ");
    string input = Console.ReadLine() ?? "";
    if (input.ToLower() == "quit")
    {
        Console.WriteLine("Goodbye, " + playerName + "!");
        return;

    }
    turn++;
}
}
