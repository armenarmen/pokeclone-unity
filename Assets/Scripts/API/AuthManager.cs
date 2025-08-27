using System;
using UnityEngine;
using PokeClone.API.Models;

namespace PokeClone.API
{
    public class AuthManager : MonoBehaviour
    {
        private static AuthManager instance;
        public static AuthManager Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("AuthManager");
                    instance = go.AddComponent<AuthManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        public static event Action<bool> OnAuthStateChanged;
        public static event Action<UserData> OnUserDataReceived;

        private UserData currentUser;
        public UserData CurrentUser => currentUser;
        public bool IsAuthenticated => !string.IsNullOrEmpty(ApiConfig.AuthToken) && !ApiConfig.IsTokenExpired();

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            DontDestroyOnLoad(gameObject);
            
            CheckStoredToken();
        }

        private void CheckStoredToken()
        {
            string token = ApiConfig.LoadToken();
            if (!string.IsNullOrEmpty(token) && !ApiConfig.IsTokenExpired())
            {
                Debug.Log("Valid token found in storage");
                OnAuthStateChanged?.Invoke(true);
            }
            else
            {
                ApiConfig.ClearToken();
                Debug.Log("No valid token found");
            }
        }

        public void Login(string email, string password, Action<bool, string> callback)
        {
            var request = new LoginRequest(email, password);
            
            ApiClient.Instance.Post<AuthResponse>(
                ApiConfig.Endpoints.Auth.Login,
                request,
                (success, response, error) =>
                {
                    if (success)
                    {
                        currentUser = response.user;
                        OnUserDataReceived?.Invoke(currentUser);
                        OnAuthStateChanged?.Invoke(true);
                        callback?.Invoke(true, "Login successful");
                        Debug.Log($"Logged in as: {currentUser.email}");
                    }
                    else
                    {
                        callback?.Invoke(false, error ?? "Login failed");
                    }
                },
                false
            );
        }

        public void Signup(string email, string password, string passwordConfirmation, Action<bool, string> callback)
        {
            var request = new SignupRequest(email, password, passwordConfirmation);
            
            ApiClient.Instance.Post<AuthResponse>(
                ApiConfig.Endpoints.Auth.Signup,
                request,
                (success, response, error) =>
                {
                    if (success)
                    {
                        currentUser = response.user;
                        OnUserDataReceived?.Invoke(currentUser);
                        OnAuthStateChanged?.Invoke(true);
                        callback?.Invoke(true, "Signup successful");
                        Debug.Log($"Signed up as: {currentUser.email}");
                    }
                    else
                    {
                        callback?.Invoke(false, error ?? "Signup failed");
                    }
                },
                false
            );
        }

        public void Logout(Action<bool> callback = null)
        {
            ApiClient.Instance.Delete<LogoutResponse>(
                ApiConfig.Endpoints.Auth.Logout,
                (success, response, error) =>
                {
                    ApiConfig.ClearToken();
                    currentUser = null;
                    OnAuthStateChanged?.Invoke(false);
                    callback?.Invoke(success);
                    Debug.Log(success ? "Logged out successfully" : $"Logout error: {error}");
                },
                true
            );
        }

        public void RefreshUserData()
        {
            if (currentUser != null)
            {
                OnUserDataReceived?.Invoke(currentUser);
            }
        }
    }
}