using System;
using System.Linq;
using System.Reflection;

[AttributeUsage(AttributeTargets.Class, Inherited = false)]
class CustomClassAttribute : Attribute
{
    public string Author { get; }
    public int Revision { get; }
    public string Description { get; }
    public string[] Reviewers { get; }

    public CustomClassAttribute(string author, int revision, string description, params string[] reviewers)
    {
        Author = author;
        Revision = revision;
        Description = description;
        Reviewers = reviewers;
    }
}

enum WeaponRarity { Common = 1, Uncommon = 2, Rare = 3, Epic = 5 }
enum GemType { Ruby, Emerald, Amethyst }
enum GemClarity { Chipped = 1, Regular = 2, Perfect = 5, Flawless = 10 }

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

[CustomClass(
    author: "Pesho",
    revision: 3,
    description: "Used for C# OOP Advanced Course - Enumerations and Attributes.",
    reviewers: new string[] { "Pesho", "Svetlio" }
)]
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

class Program
{
    static void Main()
    {
        Type weaponType = typeof(Weapon);
        var attribute = (CustomClassAttribute)Attribute.GetCustomAttribute(weaponType, typeof(CustomClassAttribute));

        while (true)
        {
            string command = Console.ReadLine().Trim();
            if (command == "END") 
                break;

            switch (command)
            {
                case "Author":
                    Console.WriteLine($"Author: {attribute.Author}");
                    break;
                case "Revision":
                    Console.WriteLine($"Revision: {attribute.Revision}");
                    break;
                case "Description":
                    Console.WriteLine($"Class description: {attribute.Description}");
                    break;
                case "Reviewers":
                    Console.WriteLine($"Reviewers: {string.Join(", ", attribute.Reviewers)}");
                    break;
            }
        }
    }
}
