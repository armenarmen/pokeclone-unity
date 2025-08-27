using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PokeClone.API.Services;
using PokeClone.Core;

namespace PokeClone.UI
{
    /// <summary>
    /// Simplified Login UI without animation dependencies
    /// </summary>
    public class SimpleLoginUI : MonoBehaviour
    {
        [Header("Input Fields")]
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;
        
        [Header("Buttons")]
        [SerializeField] private Button loginButton;
        [SerializeField] private Button signupButton;
        
        [Header("UI Elements")]
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private TMP_Text errorText;
        [SerializeField] private Toggle rememberMeToggle;

        private bool isProcessing = false;

        private void Start()
        {
            // Set up button listeners
            if (loginButton != null)
                loginButton.onClick.AddListener(OnLoginButtonClicked);
            
            if (signupButton != null)
                signupButton.onClick.AddListener(OnSignupButtonClicked);
            
            // Configure password field
            if (passwordInput != null)
                passwordInput.contentType = TMP_InputField.ContentType.Password;
            
            // Hide loading panel
            if (loadingPanel != null)
                loadingPanel.SetActive(false);
            
            // Load saved email if remember me was checked
            LoadSavedCredentials();
            
            ClearError();
        }

        private void LoadSavedCredentials()
        {
            if (PlayerPrefs.HasKey("saved_email") && emailInput != null)
            {
                emailInput.text = PlayerPrefs.GetString("saved_email", "");
                if (rememberMeToggle != null)
                    rememberMeToggle.isOn = true;
            }
        }

        private void OnLoginButtonClicked()
        {
            if (isProcessing) return;
            
            string email = emailInput != null ? emailInput.text.Trim() : "";
            string password = passwordInput != null ? passwordInput.text : "";
            
            if (!ValidateInputs(email, password))
                return;
            
            PerformLogin(email, password);
        }

        private void PerformLogin(string email, string password)
        {
            isProcessing = true;
            SetLoadingState(true);
            ClearError();
            
            // Save email if remember me is checked
            if (rememberMeToggle != null && rememberMeToggle.isOn)
            {
                PlayerPrefs.SetString("saved_email", email);
            }
            else
            {
                PlayerPrefs.DeleteKey("saved_email");
            }
            PlayerPrefs.Save();
            
            // Perform login
            AuthenticationService.Instance.Login(email, password, (success, message) =>
            {
                isProcessing = false;
                SetLoadingState(false);
                
                if (success)
                {
                    Debug.Log("Login successful! Navigating to main hub...");
                    SceneNavigator.Instance.LoadMainHub();
                }
                else
                {
                    ShowError(message);
                }
            });
        }

        private void OnSignupButtonClicked()
        {
            if (isProcessing) return;
            Debug.Log("Navigating to signup scene...");
            SceneNavigator.Instance.LoadSignup();
        }

        private bool ValidateInputs(string email, string password)
        {
            if (string.IsNullOrEmpty(email))
            {
                ShowError("Please enter your email");
                return false;
            }
            
            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email");
                return false;
            }
            
            if (string.IsNullOrEmpty(password))
            {
                ShowError("Please enter your password");
                return false;
            }
            
            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters");
                return false;
            }
            
            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void SetLoadingState(bool loading)
        {
            if (loadingPanel != null)
                loadingPanel.SetActive(loading);
            
            if (loginButton != null)
                loginButton.interactable = !loading;
            
            if (signupButton != null)
                signupButton.interactable = !loading;
            
            if (emailInput != null)
                emailInput.interactable = !loading;
            
            if (passwordInput != null)
                passwordInput.interactable = !loading;
        }

        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.gameObject.SetActive(true);
            }
            Debug.LogError($"Login Error: {message}");
        }

        private void ClearError()
        {
            if (errorText != null)
            {
                errorText.text = "";
                errorText.gameObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (loginButton != null)
                loginButton.onClick.RemoveListener(OnLoginButtonClicked);
            
            if (signupButton != null)
                signupButton.onClick.RemoveListener(OnSignupButtonClicked);
        }
    }
}