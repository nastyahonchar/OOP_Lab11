using System;
using System.Collections.Generic;
using System.Reflection;

enum WeaponRarity
{
    Common = 1,
    Uncommon = 2,
    Rare = 3,
    Epic = 5
}

enum GemType
{
    Ruby,
    Emerald,
    Amethyst
}

enum GemClarity
{
    Chipped = 1,
    Regular = 2,
    Perfect = 5,
    Flawless = 10
}

class Gem
{
    public int Strength { get; private set; }
    public int Agility { get; private set; }
    public int Vitality { get; private set; }

    public Gem(GemType type, GemClarity clarity)
    {
        int bonus = (int)clarity;
        switch (type)
        {
            case GemType.Ruby:
                Strength = 7 + bonus;
                Agility = 2 + bonus; 
                Vitality = 5 + bonus;
                break;
            case GemType.Emerald:
                Strength = 1 + bonus;
                Agility = 4 + bonus; 
                Vitality = 9 + bonus;
                break;
            case GemType.Amethyst:
                Strength = 2 + bonus;
                Agility = 8 + bonus; 
                Vitality = 4 + bonus;
                break;
            default:
                Strength = Agility = Vitality = 0;
                break;
        }
    }
}

abstract class Weapon
{
    public string Name { get; private set; }
    protected int BaseMinDamage;
    protected int BaseMaxDamage;
    protected Gem[] Sockets;

    public int MinDamage { get; protected set; }
    public int MaxDamage { get; protected set; }
    public int Strength { get; protected set; }
    public int Agility { get; protected set; }
    public int Vitality { get; protected set; }

    protected Weapon(string name, int baseMin, int baseMax, int socketsCount, WeaponRarity rarity)
    {
        Name = name;
        BaseMinDamage = baseMin * (int)rarity;
        BaseMaxDamage = baseMax * (int)rarity;
        Sockets = new Gem[socketsCount];
    }

    public void AddGem(int index, Gem gem)
    {
        if (index >= 0 && index < Sockets.Length)
            Sockets[index] = gem;
    }

    public void RemoveGem(int index)
    {
        if (index >= 0 && index < Sockets.Length)
            Sockets[index] = null;
    }

    public void CalculateDamage()
    {
        MinDamage = BaseMinDamage;
        MaxDamage = BaseMaxDamage;
        Strength = 0;
        Agility = 0;
        Vitality = 0;

        foreach (var gem in Sockets)
        {
            if (gem != null)
            {
                Strength += gem.Strength;
                Agility += gem.Agility;
                Vitality += gem.Vitality;
            }
        }

        MinDamage += Strength * 2 + Agility * 1;
        MaxDamage += Strength * 3 + Agility * 4;
    }

    public override string ToString()
    {
        return $"{Name}: {MinDamage}-{MaxDamage} Damage, +{Strength} Strength, +{Agility} Agility, +{Vitality} Vitality";
    }
}

class Axe : Weapon
{
    public Axe(string name, WeaponRarity rarity) : base(name, 5, 10, 4, rarity) { }
}

class Sword : Weapon
{
    public Sword(string name, WeaponRarity rarity) : base(name, 4, 6, 3, rarity) { }
}

class Knife : Weapon
{
    public Knife(string name, WeaponRarity rarity) : base(name, 3, 4, 2, rarity) { }
}

class Program
{
    static void Main()
    {
        List<object> weapons = new List<object>();

        Type gemType = typeof(Gem);
        Type axeType = typeof(Axe);
        Type swordType = typeof(Sword);
        Type knifeType = typeof(Knife);

        while (true)
        {
            string input = Console.ReadLine().Trim();
            if (input == "END") 
                break;

            string[] info = input.Split(';', StringSplitOptions.RemoveEmptyEntries);
            string command = info[0];

            switch (command)
            {
                case "Create":
                {
                    string[] rarityAndType = info[1].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string rarity = rarityAndType[0];
                    string type = rarityAndType[1];
                    string name = info[2];

                    WeaponRarity weaponRarity = Enum.Parse<WeaponRarity>(rarity);

                    object weapon = null;
                    switch (type)
                    {
                        case "Axe":
                            weapon = Activator.CreateInstance(axeType, name, weaponRarity);
                            break;
                        case "Sword":
                            weapon = Activator.CreateInstance(swordType, name, weaponRarity);
                            break;
                        case "Knife":
                            weapon = Activator.CreateInstance(knifeType, name, weaponRarity);
                            break;
                        default:
                            weapon = null;
                            break;
                    }

                    if (weapon != null)
                        weapons.Add(weapon);

                    break;
                }
                case "Add":
                {
                    string name = info[1];
                    int index = int.Parse(info[2]);
                    string[] gemInfo = info[3].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    string clarityName = gemInfo[0];
                    string gemName = gemInfo[1];

                    GemClarity clarity = Enum.Parse<GemClarity>(clarityName);
                    GemType gemTypeEnum = Enum.Parse<GemType>(gemName);

                    object weapon = null;
                    foreach (var w in weapons)
                    {
                        string weaponName = (string)w.GetType().GetProperty("Name").GetValue(w);
                        if (weaponName == name)
                        {
                            weapon = w;
                            break;
                        }
                    }

                    if (weapon != null)
                    {
                        object gem = Activator.CreateInstance(gemType, gemTypeEnum, clarity);
                        MethodInfo addMethod = weapon.GetType().GetMethod("AddGem");
                        addMethod.Invoke(weapon, new object[] { index, gem });
                    }
                    
                    break;
                }
                case "Remove":
                {
                    string name = info[1];
                    int index = int.Parse(info[2]);

                    object weapon = null;
                    foreach (var w in weapons)
                    {
                        string weaponName = (string)w.GetType().GetProperty("Name").GetValue(w);
                        if (weaponName == name)
                        {
                            weapon = w;
                            break;
                        }
                    }
                    

                    if (weapon != null)
                    {
                        MethodInfo removeMethod = weapon.GetType().GetMethod("RemoveGem");
                        removeMethod.Invoke(weapon, new object[] { index });
                    }
                    
                    break;
                }
                case "Print":
                {
                    string name = info[1];

                    object weapon = null;
                    foreach (var w in weapons)
                    {
                        string weaponName = (string)w.GetType().GetProperty("Name").GetValue(w);
                        if (weaponName == name)
                        {
                            weapon = w;
                            break;
                        }
                    }

                    if (weapon != null)
                    {
                        MethodInfo calcMethod = weapon.GetType().GetMethod("CalculateDamage");
                        calcMethod.Invoke(weapon, null);

                        Console.WriteLine(weapon.ToString());
                    }
                    
                    break;
                }
            }
        }
    }
}
