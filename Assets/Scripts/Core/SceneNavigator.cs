using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PokeClone.Core
{
    public class SceneNavigator : MonoBehaviour
    {
        private static SceneNavigator instance;
        public static SceneNavigator Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("SceneNavigator");
                    instance = go.AddComponent<SceneNavigator>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        public static class Scenes
        {
            public const string Splash = "SplashScene";
            public const string Login = "LoginScene";
            public const string Signup = "SignupScene";
            public const string MainHub = "MainHubScene";
            public const string CameraCapture = "CameraCaptureScene";
            public const string Collection = "CollectionScene";
            public const string Pokedex = "PokedexScene";
            public const string Profile = "ProfileScene";
            public const string AnimalDetail = "AnimalDetailScene";
        }

        public static event Action<string> OnSceneLoadStart;
        public static event Action<string> OnSceneLoadComplete;

        private bool isLoading = false;
        private string previousScene;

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

        public void LoadScene(string sceneName, bool additive = false)
        {
            if (isLoading)
            {
                Debug.LogWarning("Scene is already loading");
                return;
            }

            StartCoroutine(LoadSceneAsync(sceneName, additive));
        }

        private IEnumerator LoadSceneAsync(string sceneName, bool additive)
        {
            isLoading = true;
            previousScene = SceneManager.GetActiveScene().name;
            
            OnSceneLoadStart?.Invoke(sceneName);

            LoadSceneMode mode = additive ? LoadSceneMode.Additive : LoadSceneMode.Single;
            AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName, mode);
            
            if (asyncLoad == null)
            {
                Debug.LogError($"Failed to load scene: {sceneName}");
                isLoading = false;
                yield break;
            }

            while (!asyncLoad.isDone)
            {
                float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                Debug.Log($"Loading {sceneName}: {progress * 100}%");
                yield return null;
            }

            isLoading = false;
            OnSceneLoadComplete?.Invoke(sceneName);
            Debug.Log($"Scene loaded: {sceneName}");
        }

        public void GoBack()
        {
            if (!string.IsNullOrEmpty(previousScene))
            {
                LoadScene(previousScene);
            }
        }

        public void LoadMainHub()
        {
            LoadScene(Scenes.MainHub);
        }

        public void LoadLogin()
        {
            LoadScene(Scenes.Login);
        }

        public void LoadSignup()
        {
            LoadScene(Scenes.Signup);
        }

        public void LoadCameraCapture()
        {
            LoadScene(Scenes.CameraCapture);
        }

        public void LoadCollection()
        {
            LoadScene(Scenes.Collection);
        }

        public void LoadPokedex()
        {
            LoadScene(Scenes.Pokedex);
        }

        public void LoadProfile()
        {
            LoadScene(Scenes.Profile);
        }

        public string GetCurrentScene()
        {
            return SceneManager.GetActiveScene().name;
        }

        public bool IsSceneLoaded(string sceneName)
        {
            return SceneManager.GetSceneByName(sceneName).isLoaded;
        }
    }
}