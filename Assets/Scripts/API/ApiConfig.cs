using UnityEngine;

namespace PokeClone.API
{
    public static class ApiConfig
    {
        #if UNITY_EDITOR || DEVELOPMENT_BUILD
        private const string BASE_URL = "http://127.0.0.1:3000/api";
        #else
        private const string BASE_URL = "https://your-production-api.com/api";
        #endif

        public static string AuthToken { get; set; }

        public static class Endpoints
        {
            public static class Auth
            {
                public static string Signup => $"{BASE_URL}/signup";
                public static string Login => $"{BASE_URL}/login";
                public static string Logout => $"{BASE_URL}/logout";
            }

            public static class Captures
            {
                public static string List => $"{BASE_URL}/captures";
                public static string Get(int id) => $"{BASE_URL}/captures/{id}";
                public static string Create => $"{BASE_URL}/captures";
                public static string Update(int id) => $"{BASE_URL}/captures/{id}";
                public static string Delete(int id) => $"{BASE_URL}/captures/{id}";
            }

            public static class Animals
            {
                public static string List => $"{BASE_URL}/animals";
                public static string Get(int id) => $"{BASE_URL}/animals/{id}";
            }

            public static class CapturedAnimals
            {
                public static string List => $"{BASE_URL}/captured_animals";
                public static string Get(int id) => $"{BASE_URL}/captured_animals/{id}";
                public static string Update(int id) => $"{BASE_URL}/captured_animals/{id}";
                public static string SetNickname(int id) => $"{BASE_URL}/captured_animals/{id}/nickname";
                public static string LevelUp(int id) => $"{BASE_URL}/captured_animals/{id}/level_up";
            }
        }

        public static void SaveToken(string token)
        {
            AuthToken = token;
            PlayerPrefs.SetString("jwt_token", token);
            PlayerPrefs.SetString("token_timestamp", System.DateTime.Now.ToString());
            PlayerPrefs.Save();
        }

        public static string LoadToken()
        {
            if (string.IsNullOrEmpty(AuthToken))
            {
                AuthToken = PlayerPrefs.GetString("jwt_token", "");
            }
            return AuthToken;
        }

        public static void ClearToken()
        {
            AuthToken = null;
            PlayerPrefs.DeleteKey("jwt_token");
            PlayerPrefs.DeleteKey("token_timestamp");
            PlayerPrefs.Save();
        }

        public static bool IsTokenExpired()
        {
            string timestampStr = PlayerPrefs.GetString("token_timestamp", "");
            if (string.IsNullOrEmpty(timestampStr))
                return true;

            if (System.DateTime.TryParse(timestampStr, out System.DateTime timestamp))
            {
                return (System.DateTime.Now - timestamp).TotalHours >= 24;
            }
            return true;
        }
    }
}