using System;

namespace PokeClone.API.Models
{
    [Serializable]
    public class AnimalsResponse
    {
        public Animal[] animals;
        public int total;
    }

    [Serializable]
    public class Animal
    {
        public int id;
        public string name;
        public string latin_name;
        public string description;
        public string species_type;
        public string secondary_type;
        public string rarity;
        public int base_experience;
        public float height;
        public float weight;
        public bool is_default;
        public int hp_base;
        public int attack_base;
        public int defense_base;
        public int special_attack_base;
        public int special_defense_base;
        public int speed_base;
        public int? evolves_from_id;

        public bool IsStarter => is_default;
        
        public enum Rarity
        {
            common,
            uncommon,
            rare,
            legendary
        }

        public Rarity GetRarity()
        {
            return (Rarity)Enum.Parse(typeof(Rarity), rarity, true);
        }
    }
}