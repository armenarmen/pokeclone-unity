using System;
using System.Collections.Generic;
using UnityEngine;
using PokeClone.API.Models;

namespace PokeClone.API.Services
{
    public class AnimalService : MonoBehaviour
    {
        private static AnimalService instance;
        public static AnimalService Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("AnimalService");
                    instance = go.AddComponent<AnimalService>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        private Dictionary<int, Animal> animalCache = new Dictionary<int, Animal>();
        private Animal[] allAnimalsCache;
        private DateTime lastCacheTime;
        private readonly TimeSpan cacheExpiration = TimeSpan.FromMinutes(30);

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void GetAllAnimals(Action<bool, Animal[]> callback, bool forceRefresh = false)
        {
            if (!forceRefresh && allAnimalsCache != null && DateTime.Now - lastCacheTime < cacheExpiration)
            {
                callback?.Invoke(true, allAnimalsCache);
                return;
            }

            ApiClient.Instance.Get<AnimalsResponse>(
                ApiConfig.Endpoints.Animals.List,
                (success, response, error) =>
                {
                    if (success)
                    {
                        allAnimalsCache = response.animals;
                        lastCacheTime = DateTime.Now;
                        
                        animalCache.Clear();
                        foreach (var animal in response.animals)
                        {
                            animalCache[animal.id] = animal;
                        }
                        
                        callback?.Invoke(true, response.animals);
                    }
                    else
                    {
                        Debug.LogError($"Failed to get animals: {error}");
                        callback?.Invoke(false, null);
                    }
                },
                false
            );
        }

        public void GetAnimal(int id, Action<bool, Animal> callback)
        {
            if (animalCache.ContainsKey(id))
            {
                callback?.Invoke(true, animalCache[id]);
                return;
            }

            ApiClient.Instance.Get<Animal>(
                ApiConfig.Endpoints.Animals.Get(id),
                (success, response, error) =>
                {
                    if (success)
                    {
                        animalCache[id] = response;
                        callback?.Invoke(true, response);
                    }
                    else
                    {
                        Debug.LogError($"Failed to get animal {id}: {error}");
                        callback?.Invoke(false, null);
                    }
                },
                false
            );
        }

        public void GetAnimalsByRarity(string rarity, Action<bool, Animal[]> callback)
        {
            GetAllAnimals((success, animals) =>
            {
                if (success)
                {
                    var filtered = new List<Animal>();
                    foreach (var animal in animals)
                    {
                        if (animal.rarity.Equals(rarity, StringComparison.OrdinalIgnoreCase))
                        {
                            filtered.Add(animal);
                        }
                    }
                    callback?.Invoke(true, filtered.ToArray());
                }
                else
                {
                    callback?.Invoke(false, null);
                }
            });
        }

        public void GetStarterAnimals(Action<bool, Animal[]> callback)
        {
            GetAllAnimals((success, animals) =>
            {
                if (success)
                {
                    var starters = new List<Animal>();
                    foreach (var animal in animals)
                    {
                        if (animal.is_default)
                        {
                            starters.Add(animal);
                        }
                    }
                    callback?.Invoke(true, starters.ToArray());
                }
                else
                {
                    callback?.Invoke(false, null);
                }
            });
        }

        public void GetAnimalsByType(string type, Action<bool, Animal[]> callback)
        {
            GetAllAnimals((success, animals) =>
            {
                if (success)
                {
                    var filtered = new List<Animal>();
                    foreach (var animal in animals)
                    {
                        if (animal.species_type.Equals(type, StringComparison.OrdinalIgnoreCase) ||
                            (animal.secondary_type != null && animal.secondary_type.Equals(type, StringComparison.OrdinalIgnoreCase)))
                        {
                            filtered.Add(animal);
                        }
                    }
                    callback?.Invoke(true, filtered.ToArray());
                }
                else
                {
                    callback?.Invoke(false, null);
                }
            });
        }

        public void ClearCache()
        {
            animalCache.Clear();
            allAnimalsCache = null;
        }
    }
}