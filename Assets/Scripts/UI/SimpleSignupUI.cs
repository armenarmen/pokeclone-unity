using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PokeClone.API.Services;
using PokeClone.Core;

namespace PokeClone.UI
{
    /// <summary>
    /// Simplified Signup UI without animation dependencies
    /// </summary>
    public class SimpleSignupUI : MonoBehaviour
    {
        [Header("Input Fields")]
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;
        [SerializeField] private TMP_InputField confirmPasswordInput;
        
        [Header("Buttons")]
        [SerializeField] private Button signupButton;
        [SerializeField] private Button loginButton;
        [SerializeField] private Button backButton;
        
        [Header("UI Elements")]
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private TMP_Text errorText;
        [SerializeField] private Toggle termsToggle;

        private bool isProcessing = false;

        private void Start()
        {
            // Set up button listeners
            if (signupButton != null)
                signupButton.onClick.AddListener(OnSignupButtonClicked);
            
            if (loginButton != null)
                loginButton.onClick.AddListener(OnLoginButtonClicked);
            
            if (backButton != null)
                backButton.onClick.AddListener(OnBackButtonClicked);
            
            // Configure password fields
            if (passwordInput != null)
                passwordInput.contentType = TMP_InputField.ContentType.Password;
            
            if (confirmPasswordInput != null)
                confirmPasswordInput.contentType = TMP_InputField.ContentType.Password;
            
            // Hide loading panel
            if (loadingPanel != null)
                loadingPanel.SetActive(false);
            
            ClearError();
        }

        private void OnSignupButtonClicked()
        {
            if (isProcessing) return;
            
            string email = emailInput != null ? emailInput.text.Trim() : "";
            string password = passwordInput != null ? passwordInput.text : "";
            string confirmPassword = confirmPasswordInput != null ? confirmPasswordInput.text : "";
            
            if (!ValidateInputs(email, password, confirmPassword))
                return;
            
            PerformSignup(email, password, confirmPassword);
        }

        private void PerformSignup(string email, string password, string confirmPassword)
        {
            isProcessing = true;
            SetLoadingState(true);
            ClearError();
            
            AuthenticationService.Instance.Signup(email, password, confirmPassword, (success, message) =>
            {
                isProcessing = false;
                SetLoadingState(false);
                
                if (success)
                {
                    Debug.Log("Signup successful! Navigating to main hub...");
                    ShowSuccess("Account created successfully!");
                    
                    // Navigate after a short delay
                    Invoke(nameof(NavigateToMainHub), 1.5f);
                }
                else
                {
                    ShowError(message);
                }
            });
        }

        private void NavigateToMainHub()
        {
            SceneNavigator.Instance.LoadMainHub();
        }

        private void OnLoginButtonClicked()
        {
            if (isProcessing) return;
            Debug.Log("Navigating to login scene...");
            SceneNavigator.Instance.LoadLogin();
        }

        private void OnBackButtonClicked()
        {
            if (isProcessing) return;
            SceneNavigator.Instance.GoBack();
        }

        private bool ValidateInputs(string email, string password, string confirmPassword)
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
                ShowError("Please enter a password");
                return false;
            }
            
            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters");
                return false;
            }
            
            if (password != confirmPassword)
            {
                ShowError("Passwords do not match");
                return false;
            }
            
            if (termsToggle != null && !termsToggle.isOn)
            {
                ShowError("Please accept the terms and conditions");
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
            
            if (signupButton != null)
                signupButton.interactable = !loading;
            
            if (loginButton != null)
                loginButton.interactable = !loading;
            
            if (emailInput != null)
                emailInput.interactable = !loading;
            
            if (passwordInput != null)
                passwordInput.interactable = !loading;
            
            if (confirmPasswordInput != null)
                confirmPasswordInput.interactable = !loading;
            
            if (termsToggle != null)
                termsToggle.interactable = !loading;
        }

        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.color = Color.red;
                errorText.gameObject.SetActive(true);
            }
            Debug.LogError($"Signup Error: {message}");
        }

        private void ShowSuccess(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.color = Color.green;
                errorText.gameObject.SetActive(true);
            }
            Debug.Log($"Success: {message}");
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
            if (signupButton != null)
                signupButton.onClick.RemoveListener(OnSignupButtonClicked);
            
            if (loginButton != null)
                loginButton.onClick.RemoveListener(OnLoginButtonClicked);
            
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackButtonClicked);
        }
    }
}