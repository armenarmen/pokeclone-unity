using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PokeClone.API.Services;
using PokeClone.Core;
using PokeClone.Utils;

namespace PokeClone.UI
{
    public class LoginUI : MonoBehaviour
    {
        [Header("Input Fields")]
        [SerializeField] private TMP_InputField emailInput;
        [SerializeField] private TMP_InputField passwordInput;
        
        [Header("Buttons")]
        [SerializeField] private Button loginButton;
        [SerializeField] private Button signupButton;
        [SerializeField] private Button forgotPasswordButton;
        
        [Header("UI Elements")]
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private TMP_Text errorText;
        [SerializeField] private Toggle rememberMeToggle;
        
        [Header("Visual")]
        [SerializeField] private Image logoImage;
        [SerializeField] private CanvasGroup formCanvasGroup;

        private bool isProcessing = false;

        private void Start()
        {
            InitializeUI();
            LoadSavedCredentials();
            
            loginButton.onClick.AddListener(OnLoginButtonClicked);
            signupButton.onClick.AddListener(OnSignupButtonClicked);
            
            if (forgotPasswordButton != null)
                forgotPasswordButton.onClick.AddListener(OnForgotPasswordClicked);
            
            emailInput.onEndEdit.AddListener(ValidateEmail);
            passwordInput.contentType = TMP_InputField.ContentType.Password;
            
            if (loadingPanel != null)
                loadingPanel.SetActive(false);
            
            ClearError();
        }

        private void InitializeUI()
        {
            if (formCanvasGroup != null)
            {
                formCanvasGroup.alpha = 0f;
                LeanTween.alphaCanvas(formCanvasGroup, 1f, 0.5f).setEaseOutQuad();
            }
        }

        private void LoadSavedCredentials()
        {
            if (rememberMeToggle != null && PlayerPrefs.HasKey("saved_email"))
            {
                emailInput.text = PlayerPrefs.GetString("saved_email", "");
                rememberMeToggle.isOn = true;
            }
        }

        private void OnLoginButtonClicked()
        {
            if (isProcessing) return;
            
            string email = emailInput.text.Trim();
            string password = passwordInput.text;
            
            if (!ValidateInputs(email, password))
                return;
            
            PerformLogin(email, password);
        }

        private void PerformLogin(string email, string password)
        {
            isProcessing = true;
            SetLoadingState(true);
            ClearError();
            
            if (rememberMeToggle != null && rememberMeToggle.isOn)
            {
                PlayerPrefs.SetString("saved_email", email);
            }
            else
            {
                PlayerPrefs.DeleteKey("saved_email");
            }
            PlayerPrefs.Save();
            
            AuthenticationService.Instance.Login(email, password, (success, message) =>
            {
                isProcessing = false;
                SetLoadingState(false);
                
                if (success)
                {
                    Debug.Log("Login successful!");
                    AnimateSuccess(() =>
                    {
                        SceneNavigator.Instance.LoadMainHub();
                    });
                }
                else
                {
                    ShowError(message);
                    ShakeForm();
                }
            });
        }

        private void OnSignupButtonClicked()
        {
            if (isProcessing) return;
            SceneNavigator.Instance.LoadSignup();
        }

        private void OnForgotPasswordClicked()
        {
            ShowError("Password recovery coming soon!");
        }

        private bool ValidateInputs(string email, string password)
        {
            if (string.IsNullOrEmpty(email))
            {
                ShowError("Please enter your email");
                ShakeInput(emailInput);
                return false;
            }
            
            if (!IsValidEmail(email))
            {
                ShowError("Please enter a valid email");
                ShakeInput(emailInput);
                return false;
            }
            
            if (string.IsNullOrEmpty(password))
            {
                ShowError("Please enter your password");
                ShakeInput(passwordInput);
                return false;
            }
            
            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters");
                ShakeInput(passwordInput);
                return false;
            }
            
            return true;
        }

        private void ValidateEmail(string email)
        {
            if (!string.IsNullOrEmpty(email) && !IsValidEmail(email))
            {
                ShowError("Invalid email format");
            }
            else
            {
                ClearError();
            }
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
            
            loginButton.interactable = !loading;
            signupButton.interactable = !loading;
            emailInput.interactable = !loading;
            passwordInput.interactable = !loading;
        }

        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.gameObject.SetActive(true);
                
                LeanTween.cancel(errorText.gameObject);
                errorText.alpha = 0f;
                LeanTween.alphaText(errorText.rectTransform, 1f, 0.3f);
            }
        }

        private void ClearError()
        {
            if (errorText != null)
            {
                errorText.text = "";
                errorText.gameObject.SetActive(false);
            }
        }

        private void ShakeInput(TMP_InputField input)
        {
            if (input != null)
            {
                RectTransform rect = input.GetComponent<RectTransform>();
                LeanTween.cancel(rect);
                LeanTween.moveX(rect, rect.position.x + 10f, 0.1f)
                    .setEaseShake()
                    .setLoopCount(3);
            }
        }

        private void ShakeForm()
        {
            if (formCanvasGroup != null)
            {
                RectTransform rect = formCanvasGroup.GetComponent<RectTransform>();
                LeanTween.cancel(rect);
                LeanTween.moveX(rect, rect.position.x + 15f, 0.1f)
                    .setEaseShake()
                    .setLoopCount(2);
            }
        }

        private void AnimateSuccess(System.Action onComplete)
        {
            if (formCanvasGroup != null)
            {
                LeanTween.alphaCanvas(formCanvasGroup, 0f, 0.3f)
                    .setEaseInQuad()
                    .setOnComplete(onComplete);
            }
            else
            {
                onComplete?.Invoke();
            }
        }

        private void OnDestroy()
        {
            loginButton?.onClick.RemoveAllListeners();
            signupButton?.onClick.RemoveAllListeners();
            forgotPasswordButton?.onClick.RemoveAllListeners();
            emailInput?.onEndEdit.RemoveAllListeners();
        }
    }
}