using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PokeClone.API.Services;
using PokeClone.Core;
using PokeClone.Utils;

namespace PokeClone.UI
{
    public class SignupUI : MonoBehaviour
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
        [SerializeField] private Button termsButton;
        
        [Header("Password Strength")]
        [SerializeField] private GameObject passwordStrengthPanel;
        [SerializeField] private Image strengthBar;
        [SerializeField] private TMP_Text strengthText;
        
        [Header("Visual")]
        [SerializeField] private CanvasGroup formCanvasGroup;

        private bool isProcessing = false;
        private Color weakColor = Color.red;
        private Color mediumColor = Color.yellow;
        private Color strongColor = Color.green;

        private void Start()
        {
            InitializeUI();
            
            signupButton.onClick.AddListener(OnSignupButtonClicked);
            loginButton.onClick.AddListener(OnLoginButtonClicked);
            
            if (backButton != null)
                backButton.onClick.AddListener(OnBackButtonClicked);
            
            if (termsButton != null)
                termsButton.onClick.AddListener(OnTermsButtonClicked);
            
            passwordInput.contentType = TMP_InputField.ContentType.Password;
            confirmPasswordInput.contentType = TMP_InputField.ContentType.Password;
            
            passwordInput.onValueChanged.AddListener(OnPasswordChanged);
            confirmPasswordInput.onEndEdit.AddListener(ValidatePasswordMatch);
            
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
            
            if (passwordStrengthPanel != null)
                passwordStrengthPanel.SetActive(false);
        }

        private void OnSignupButtonClicked()
        {
            if (isProcessing) return;
            
            string email = emailInput.text.Trim();
            string password = passwordInput.text;
            string confirmPassword = confirmPasswordInput.text;
            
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
                    Debug.Log("Signup successful!");
                    ShowSuccess(() =>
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

        private void OnLoginButtonClicked()
        {
            if (isProcessing) return;
            SceneNavigator.Instance.LoadLogin();
        }

        private void OnBackButtonClicked()
        {
            if (isProcessing) return;
            SceneNavigator.Instance.GoBack();
        }

        private void OnTermsButtonClicked()
        {
            Application.OpenURL("https://your-terms-url.com");
        }

        private bool ValidateInputs(string email, string password, string confirmPassword)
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
                ShowError("Please enter a password");
                ShakeInput(passwordInput);
                return false;
            }
            
            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters");
                ShakeInput(passwordInput);
                return false;
            }
            
            if (password != confirmPassword)
            {
                ShowError("Passwords do not match");
                ShakeInput(confirmPasswordInput);
                return false;
            }
            
            if (termsToggle != null && !termsToggle.isOn)
            {
                ShowError("Please accept the terms and conditions");
                return false;
            }
            
            return true;
        }

        private void OnPasswordChanged(string password)
        {
            if (passwordStrengthPanel != null)
            {
                if (string.IsNullOrEmpty(password))
                {
                    passwordStrengthPanel.SetActive(false);
                    return;
                }
                
                passwordStrengthPanel.SetActive(true);
                
                int strength = CalculatePasswordStrength(password);
                UpdatePasswordStrengthUI(strength);
            }
        }

        private int CalculatePasswordStrength(string password)
        {
            int strength = 0;
            
            if (password.Length >= 6) strength++;
            if (password.Length >= 10) strength++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"\d")) strength++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[A-Z]")) strength++;
            if (System.Text.RegularExpressions.Regex.IsMatch(password, @"[!@#$%^&*(),.?""':{}|<>]")) strength++;
            
            return Mathf.Min(strength, 3);
        }

        private void UpdatePasswordStrengthUI(int strength)
        {
            if (strengthBar == null || strengthText == null) return;
            
            float fillAmount = strength / 3f;
            strengthBar.fillAmount = fillAmount;
            
            switch (strength)
            {
                case 0:
                case 1:
                    strengthBar.color = weakColor;
                    strengthText.text = "Weak";
                    strengthText.color = weakColor;
                    break;
                case 2:
                    strengthBar.color = mediumColor;
                    strengthText.text = "Medium";
                    strengthText.color = mediumColor;
                    break;
                case 3:
                    strengthBar.color = strongColor;
                    strengthText.text = "Strong";
                    strengthText.color = strongColor;
                    break;
            }
        }

        private void ValidatePasswordMatch(string confirmPassword)
        {
            if (!string.IsNullOrEmpty(confirmPassword) && passwordInput.text != confirmPassword)
            {
                ShowError("Passwords do not match");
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
            
            signupButton.interactable = !loading;
            loginButton.interactable = !loading;
            emailInput.interactable = !loading;
            passwordInput.interactable = !loading;
            confirmPasswordInput.interactable = !loading;
            
            if (termsToggle != null)
                termsToggle.interactable = !loading;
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

        private void ShowSuccess(System.Action onComplete)
        {
            if (errorText != null)
            {
                errorText.color = Color.green;
                ShowError("Account created successfully!");
            }
            
            if (formCanvasGroup != null)
            {
                LeanTween.alphaCanvas(formCanvasGroup, 0f, 0.5f)
                    .setEaseInQuad()
                    .setDelay(1f)
                    .setOnComplete(onComplete);
            }
            else
            {
                onComplete?.Invoke();
            }
        }

        private void OnDestroy()
        {
            signupButton?.onClick.RemoveAllListeners();
            loginButton?.onClick.RemoveAllListeners();
            backButton?.onClick.RemoveAllListeners();
            termsButton?.onClick.RemoveAllListeners();
            passwordInput?.onValueChanged.RemoveAllListeners();
            confirmPasswordInput?.onEndEdit.RemoveAllListeners();
        }
    }
}