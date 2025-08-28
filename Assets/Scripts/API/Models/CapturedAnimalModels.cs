using System;

namespace PokeClone.API.Models
{
    [Serializable]
    public class CapturedAnimalsResponse
    {
        public CapturedAnimal[] captured_animals;
        public int total;
        public int shiny_count;
    }

    [Serializable]
    public class CapturedAnimal
    {
        public int id;
        public string nickname;
        public int level;
        public int experience_points;
        public bool is_shiny;
        public string nature;
        public int hp_current;
        public int hp_max;
        public int attack;
        public int defense;
        public int special_attack;
        public int special_defense;
        public int speed;
        public AnimalBase animal;
        public int capture_id;
        public string captured_at;
        public CaptureInfo capture;

        public string DisplayName => !string.IsNullOrEmpty(nickname) ? nickname : animal?.name;
        
        public float HealthPercentage => hp_max > 0 ? (float)hp_current / hp_max : 0f;

        public bool IsFullHealth => hp_current >= hp_max;
    }

    [Serializable]
    public class AnimalBase
    {
        public int id;
        public string name;
        public string species_type;
        public string rarity;
    }

    [Serializable]
    public class NicknameRequest
    {
        public string nickname;

        public NicknameRequest(string name)
        {
            nickname = name;
        }
    }

    [Serializable]
    public class LevelUpResponse
    {
        public string message;
        public CapturedAnimal captured_animal;
    }

    [Serializable]
    public class UpdateCapturedAnimalRequest
    {
        public string nickname;
        public int? hp_current;
    }

    [Serializable]
    public class CaptureInfo
    {
        public int id;
        public string title;
        public string description;
        public string captured_at;
        public string photo_url;
        public PhotoMetadata photo_metadata;
    }
}