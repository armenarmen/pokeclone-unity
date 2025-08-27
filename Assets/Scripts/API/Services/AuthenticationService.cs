using System;
using UnityEngine;
using PokeClone.API.Models;

namespace PokeClone.API.Services
{
    public class AuthenticationService : MonoBehaviour
    {
        private static AuthenticationService instance;
        public static AuthenticationService Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("AuthenticationService");
                    instance = go.AddComponent<AuthenticationService>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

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

        public void Login(string email, string password, Action<bool, string> callback)
        {
            AuthManager.Instance.Login(email, password, callback);
        }

        public void Signup(string email, string password, string passwordConfirmation, Action<bool, string> callback)
        {
            if (password != passwordConfirmation)
            {
                callback?.Invoke(false, "Passwords do not match");
                return;
            }

            if (password.Length < 6)
            {
                callback?.Invoke(false, "Password must be at least 6 characters");
                return;
            }

            if (!IsValidEmail(email))
            {
                callback?.Invoke(false, "Invalid email format");
                return;
            }

            AuthManager.Instance.Signup(email, password, passwordConfirmation, callback);
        }

        public void Logout(Action<bool> callback = null)
        {
            AuthManager.Instance.Logout(callback);
        }

        public bool IsAuthenticated()
        {
            return AuthManager.Instance.IsAuthenticated;
        }

        public UserData GetCurrentUser()
        {
            return AuthManager.Instance.CurrentUser;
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
    }
}