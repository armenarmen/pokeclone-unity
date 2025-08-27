using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PokeClone.API;
using PokeClone.API.Services;
using PokeClone.Core;

namespace PokeClone.UI
{
    public class MainHubUI : MonoBehaviour
    {
        [Header("Buttons")]
        [SerializeField] private Button cameraButton;
        [SerializeField] private Button collectionButton;
        [SerializeField] private Button pokedexButton;
        [SerializeField] private Button profileButton;
        [SerializeField] private Button logoutButton;
        
        [Header("UI Elements")]
        [SerializeField] private TMP_Text welcomeText;
        [SerializeField] private TMP_Text userEmailText;

        private void Start()
        {
            SetupButtons();
            DisplayUserInfo();
            
            // Auto-find buttons if not assigned
            if (cameraButton == null)
                cameraButton = GameObject.Find("CameraButton")?.GetComponent<Button>();
            if (collectionButton == null)
                collectionButton = GameObject.Find("CollectionButton")?.GetComponent<Button>();
            if (logoutButton == null)
                logoutButton = GameObject.Find("LogoutButton")?.GetComponent<Button>();
                
            // Add listeners
            if (cameraButton != null)
                cameraButton.onClick.AddListener(OnCameraClicked);
            if (collectionButton != null)
                collectionButton.onClick.AddListener(OnCollectionClicked);
            if (logoutButton != null)
                logoutButton.onClick.AddListener(OnLogoutClicked);
        }

        private void SetupButtons()
        {
            // This will be called even if buttons aren't assigned in inspector
            Debug.Log("Main Hub loaded - User is authenticated!");
        }

        private void DisplayUserInfo()
        {
            var user = AuthenticationService.Instance?.GetCurrentUser();
            if (user != null)
            {
                if (welcomeText != null)
                    welcomeText.text = $"Welcome, {user.email}!";
                    
                if (userEmailText != null)
                    userEmailText.text = user.email;
                    
                Debug.Log($"Current user: {user.email} (ID: {user.id})");
            }
            else
            {
                Debug.Log("No user data available");
            }
        }

        private void OnCameraClicked()
        {
            Debug.Log("Camera button clicked - Opening camera capture...");
            
            // Check for camera permissions first
            #if UNITY_IOS || UNITY_ANDROID
            if (!Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                StartCoroutine(RequestCameraPermission());
            }
            else
            {
                LoadCameraScene();
            }
            #else
            LoadCameraScene();
            #endif
        }

        private System.Collections.IEnumerator RequestCameraPermission()
        {
            yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);
            if (Application.HasUserAuthorization(UserAuthorization.WebCam))
            {
                LoadCameraScene();
            }
            else
            {
                Debug.LogError("Camera permission denied!");
            }
        }

        private void LoadCameraScene()
        {
            // For now, just log since we haven't created the camera scene yet
            Debug.Log("Would load CameraCaptureScene here");
            // SceneNavigator.Instance.LoadCameraCapture();
        }

        private void OnCollectionClicked()
        {
            Debug.Log("Collection button clicked - Loading collection...");
            
            // Fetch user's captured animals
            CapturedAnimalService.Instance.GetAllCapturedAnimals((success, animals, total, shinyCount) =>
            {
                if (success)
                {
                    Debug.Log($"You have {total} captured animals ({shinyCount} shiny!)");
                    if (animals != null && animals.Length > 0)
                    {
                        foreach (var animal in animals)
                        {
                            Debug.Log($"- {animal.DisplayName} (Level {animal.level}, {animal.animal.rarity})");
                        }
                    }
                }
                else
                {
                    Debug.Log("Failed to load collection - Are you connected to the API?");
                }
            });
            
            // Would navigate to collection scene
            // SceneNavigator.Instance.LoadCollection();
        }

        private void OnPokedexClicked()
        {
            Debug.Log("Pokedex button clicked");
            
            // Fetch all available animals
            AnimalService.Instance.GetAllAnimals((success, animals) =>
            {
                if (success && animals != null)
                {
                    Debug.Log($"Pokedex: {animals.Length} species discovered");
                    
                    // Show first 5 as example
                    int count = Mathf.Min(5, animals.Length);
                    for (int i = 0; i < count; i++)
                    {
                        var animal = animals[i];
                        Debug.Log($"- {animal.name} ({animal.species_type}, {animal.rarity})");
                    }
                }
                else
                {
                    Debug.Log("Failed to load Pokedex data");
                }
            });
        }

        private void OnProfileClicked()
        {
            Debug.Log("Profile button clicked");
            // SceneNavigator.Instance.LoadProfile();
        }

        private void OnLogoutClicked()
        {
            Debug.Log("Logout button clicked");
            
            AuthenticationService.Instance.Logout((success) =>
            {
                if (success)
                {
                    Debug.Log("Logged out successfully");
                    SceneNavigator.Instance.LoadLogin();
                }
                else
                {
                    Debug.Log("Logout failed, forcing local logout");
                    ApiConfig.ClearToken();
                    SceneNavigator.Instance.LoadLogin();
                }
            });
        }

        private void OnDestroy()
        {
            // Clean up listeners
            if (cameraButton != null)
                cameraButton.onClick.RemoveListener(OnCameraClicked);
            if (collectionButton != null)
                collectionButton.onClick.RemoveListener(OnCollectionClicked);
            if (pokedexButton != null)
                pokedexButton.onClick.RemoveListener(OnPokedexClicked);
            if (profileButton != null)
                profileButton.onClick.RemoveListener(OnProfileClicked);
            if (logoutButton != null)
                logoutButton.onClick.RemoveListener(OnLogoutClicked);
        }
    }
}