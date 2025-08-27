using System;

namespace PokeClone.API.Models
{
    [Serializable]
    public class LoginRequest
    {
        public UserCredentials user;

        public LoginRequest(string email, string password)
        {
            user = new UserCredentials { email = email, password = password };
        }
    }

    [Serializable]
    public class SignupRequest
    {
        public SignupCredentials user;

        public SignupRequest(string email, string password, string passwordConfirmation)
        {
            user = new SignupCredentials 
            { 
                email = email, 
                password = password,
                password_confirmation = passwordConfirmation
            };
        }
    }

    [Serializable]
    public class UserCredentials
    {
        public string email;
        public string password;
    }

    [Serializable]
    public class SignupCredentials
    {
        public string email;
        public string password;
        public string password_confirmation;
    }

    [Serializable]
    public class AuthResponse
    {
        public string message;
        public UserData user;
    }

    [Serializable]
    public class UserData
    {
        public int id;
        public string email;
    }

    [Serializable]
    public class LogoutResponse
    {
        public string message;
    }
}