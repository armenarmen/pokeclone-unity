using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using PokeClone.API.Models;

namespace PokeClone.API.Services
{
    public class CapturedAnimalService : MonoBehaviour
    {
        private static CapturedAnimalService instance;
        public static CapturedAnimalService Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("CapturedAnimalService");
                    instance = go.AddComponent<CapturedAnimalService>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        public static event Action<CapturedAnimal[]> OnCollectionUpdated;
        public static event Action<CapturedAnimal> OnAnimalLevelUp;
        public static event Action<CapturedAnimal> OnAnimalNicknameChanged;

        private CapturedAnimal[] collectionCache;
        private DateTime lastCacheTime;
        private readonly TimeSpan cacheExpiration = TimeSpan.FromMinutes(5);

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

        public void GetAllCapturedAnimals(Action<bool, CapturedAnimal[], int, int> callback, bool forceRefresh = false)
        {
            if (!forceRefresh && collectionCache != null && DateTime.Now - lastCacheTime < cacheExpiration)
            {
                var shinyCount = collectionCache.Count(a => a.is_shiny);
                callback?.Invoke(true, collectionCache, collectionCache.Length, shinyCount);
                return;
            }

            ApiClient.Instance.Get<CapturedAnimalsResponse>(
                ApiConfig.Endpoints.CapturedAnimals.List,
                (success, response, error) =>
                {
                    if (success)
                    {
                        collectionCache = response.captured_animals;
                        lastCacheTime = DateTime.Now;
                        OnCollectionUpdated?.Invoke(collectionCache);
                        callback?.Invoke(true, response.captured_animals, response.total, response.shiny_count);
                    }
                    else
                    {
                        Debug.LogError($"Failed to get captured animals: {error}");
                        callback?.Invoke(false, null, 0, 0);
                    }
                }
            );
        }

        public void GetCapturedAnimal(int id, Action<bool, CapturedAnimal> callback)
        {
            ApiClient.Instance.Get<CapturedAnimal>(
                ApiConfig.Endpoints.CapturedAnimals.Get(id),
                (success, response, error) =>
                {
                    if (success)
                    {
                        UpdateCacheItem(response);
                        callback?.Invoke(true, response);
                    }
                    else
                    {
                        Debug.LogError($"Failed to get captured animal {id}: {error}");
                        callback?.Invoke(false, null);
                    }
                }
            );
        }

        public void SetNickname(int id, string nickname, Action<bool, CapturedAnimal> callback)
        {
            var request = new NicknameRequest(nickname);
            
            ApiClient.Instance.Patch<CapturedAnimal>(
                ApiConfig.Endpoints.CapturedAnimals.SetNickname(id),
                request,
                (success, response, error) =>
                {
                    if (success)
                    {
                        UpdateCacheItem(response);
                        OnAnimalNicknameChanged?.Invoke(response);
                        callback?.Invoke(true, response);
                        Debug.Log($"Nickname changed to {nickname}");
                    }
                    else
                    {
                        Debug.LogError($"Failed to set nickname: {error}");
                        callback?.Invoke(false, null);
                    }
                }
            );
        }

        public void LevelUpAnimal(int id, Action<bool, string, CapturedAnimal> callback)
        {
            ApiClient.Instance.Patch<LevelUpResponse>(
                ApiConfig.Endpoints.CapturedAnimals.LevelUp(id),
                null,
                (success, response, error) =>
                {
                    if (success)
                    {
                        UpdateCacheItem(response.captured_animal);
                        OnAnimalLevelUp?.Invoke(response.captured_animal);
                        callback?.Invoke(true, response.message, response.captured_animal);
                        Debug.Log(response.message);
                    }
                    else
                    {
                        Debug.LogError($"Failed to level up animal: {error}");
                        callback?.Invoke(false, error, null);
                    }
                }
            );
        }

        public void UpdateCapturedAnimal(int id, string nickname, int? hpCurrent, Action<bool, CapturedAnimal> callback)
        {
            var request = new UpdateCapturedAnimalRequest
            {
                nickname = nickname,
                hp_current = hpCurrent
            };

            ApiClient.Instance.Patch<CapturedAnimal>(
                ApiConfig.Endpoints.CapturedAnimals.Update(id),
                request,
                (success, response, error) =>
                {
                    if (success)
                    {
                        UpdateCacheItem(response);
                        callback?.Invoke(true, response);
                    }
                    else
                    {
                        Debug.LogError($"Failed to update captured animal: {error}");
                        callback?.Invoke(false, null);
                    }
                }
            );
        }

        public void GetShinyAnimals(Action<bool, CapturedAnimal[]> callback)
        {
            GetAllCapturedAnimals((success, animals, total, shinyCount) =>
            {
                if (success)
                {
                    var shinyAnimals = animals.Where(a => a.is_shiny).ToArray();
                    callback?.Invoke(true, shinyAnimals);
                }
                else
                {
                    callback?.Invoke(false, null);
                }
            });
        }

        public void GetAnimalsByLevel(int minLevel, Action<bool, CapturedAnimal[]> callback)
        {
            GetAllCapturedAnimals((success, animals, total, shinyCount) =>
            {
                if (success)
                {
                    var filtered = animals.Where(a => a.level >= minLevel).ToArray();
                    callback?.Invoke(true, filtered);
                }
                else
                {
                    callback?.Invoke(false, null);
                }
            });
        }

        public void GetAnimalsByRarity(string rarity, Action<bool, CapturedAnimal[]> callback)
        {
            GetAllCapturedAnimals((success, animals, total, shinyCount) =>
            {
                if (success)
                {
                    var filtered = animals.Where(a => a.animal.rarity.Equals(rarity, StringComparison.OrdinalIgnoreCase)).ToArray();
                    callback?.Invoke(true, filtered);
                }
                else
                {
                    callback?.Invoke(false, null);
                }
            });
        }

        private void UpdateCacheItem(CapturedAnimal updatedAnimal)
        {
            if (collectionCache != null)
            {
                for (int i = 0; i < collectionCache.Length; i++)
                {
                    if (collectionCache[i].id == updatedAnimal.id)
                    {
                        collectionCache[i] = updatedAnimal;
                        OnCollectionUpdated?.Invoke(collectionCache);
                        break;
                    }
                }
            }
        }

        public void ClearCache()
        {
            collectionCache = null;
        }
    }
}