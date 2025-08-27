using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using PokeClone.API;
using PokeClone.API.Services;

namespace PokeClone.Core
{
    public class AppInitializer : MonoBehaviour
    {
        [Header("Settings")]
        [SerializeField] private float minimumSplashDuration = 2f;
        [SerializeField] private bool autoLogin = true;
        
        [Header("UI Elements")]
        [SerializeField] private GameObject loadingIndicator;
        [SerializeField] private TMPro.TMP_Text statusText;
        [SerializeField] private UnityEngine.UI.Image progressBar;
        
        private float startTime;

        private void Start()
        {
            startTime = Time.time;
            StartCoroutine(InitializeApp());
        }

        private IEnumerator InitializeApp()
        {
            UpdateStatus("Initializing...", 0.1f);
            
            InitializeSingletons();
            yield return new WaitForSeconds(0.5f);
            
            UpdateStatus("Loading configuration...", 0.3f);
            LoadConfiguration();
            yield return new WaitForSeconds(0.5f);
            
            UpdateStatus("Checking authentication...", 0.5f);
            bool isAuthenticated = false;
            yield return StartCoroutine(CheckAuthentication((result) => isAuthenticated = result));
            
            UpdateStatus("Loading assets...", 0.7f);
            yield return LoadEssentialAssets();
            
            UpdateStatus("Ready!", 1f);
            
            float elapsedTime = Time.time - startTime;
            if (elapsedTime < minimumSplashDuration)
            {
                yield return new WaitForSeconds(minimumSplashDuration - elapsedTime);
            }
            
            NavigateToNextScene(isAuthenticated);
        }

        private void InitializeSingletons()
        {
            var apiClient = ApiClient.Instance;
            var authManager = AuthManager.Instance;
            var authService = AuthenticationService.Instance;
            var captureService = CaptureService.Instance;
            var animalService = AnimalService.Instance;
            var capturedAnimalService = CapturedAnimalService.Instance;
            var sceneNavigator = SceneNavigator.Instance;
            
            Debug.Log("All singletons initialized");
        }

        private void LoadConfiguration()
        {
            ApiConfig.LoadToken();
            
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            
            Input.location.Start();
            
            Debug.Log("Configuration loaded");
        }

        private IEnumerator CheckAuthentication(System.Action<bool> callback)
        {
            if (!autoLogin)
            {
                callback?.Invoke(false);
                yield break;
            }
            
            string token = ApiConfig.LoadToken();
            if (string.IsNullOrEmpty(token))
            {
                Debug.Log("No stored token found");
                callback?.Invoke(false);
                yield break;
            }
            
            if (ApiConfig.IsTokenExpired())
            {
                Debug.Log("Token expired");
                ApiConfig.ClearToken();
                callback?.Invoke(false);
                yield break;
            }
            
            Debug.Log("Valid token found, user is authenticated");
            callback?.Invoke(true);
        }

        private IEnumerator LoadEssentialAssets()
        {
            yield return new WaitForSeconds(0.5f);
            
            Debug.Log("Essential assets loaded");
        }

        private void NavigateToNextScene(bool isAuthenticated)
        {
            if (isAuthenticated)
            {
                Debug.Log("User authenticated, loading main hub");
                LoadScene("MainHubScene");
            }
            else
            {
                Debug.Log("User not authenticated, loading login");
                LoadScene("LoginScene");
            }
        }

        private void LoadScene(string sceneName)
        {
            if (Application.CanStreamedLevelBeLoaded(sceneName))
            {
                SceneManager.LoadScene(sceneName);
            }
            else
            {
                Debug.LogWarning($"Scene {sceneName} not found in build settings. Loading SampleScene instead.");
                SceneManager.LoadScene("SampleScene");
            }
        }

        private void UpdateStatus(string status, float progress)
        {
            if (statusText != null)
                statusText.text = status;
            
            if (progressBar != null)
                progressBar.fillAmount = progress;
            
            Debug.Log($"Initialization: {status} ({progress * 100:F0}%)");
        }
    }
}