using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace PokeClone.API
{
    public class ApiClient : MonoBehaviour
    {
        private static ApiClient instance;
        public static ApiClient Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("ApiClient");
                    instance = go.AddComponent<ApiClient>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        public delegate void ApiCallback<T>(bool success, T response, string error);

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

        #region GET Requests
        public void Get<T>(string endpoint, ApiCallback<T> callback, bool requireAuth = true)
        {
            StartCoroutine(GetRequest(endpoint, callback, requireAuth));
        }

        private IEnumerator GetRequest<T>(string endpoint, ApiCallback<T> callback, bool requireAuth)
        {
            using (UnityWebRequest www = UnityWebRequest.Get(endpoint))
            {
                SetHeaders(www, requireAuth);
                
                yield return www.SendWebRequest();
                
                HandleResponse(www, callback);
            }
        }
        #endregion

        #region POST Requests
        public void Post<T>(string endpoint, object data, ApiCallback<T> callback, bool requireAuth = true)
        {
            StartCoroutine(PostRequest(endpoint, data, callback, requireAuth));
        }

        private IEnumerator PostRequest<T>(string endpoint, object data, ApiCallback<T> callback, bool requireAuth)
        {
            string jsonData = JsonUtility.ToJson(data);
            
            using (UnityWebRequest www = UnityWebRequest.Post(endpoint, jsonData, "application/json"))
            {
                SetHeaders(www, requireAuth);
                
                yield return www.SendWebRequest();
                
                HandleResponse(www, callback);
            }
        }

        public void PostForm<T>(string endpoint, WWWForm form, ApiCallback<T> callback, bool requireAuth = true)
        {
            StartCoroutine(PostFormRequest(endpoint, form, callback, requireAuth));
        }

        private IEnumerator PostFormRequest<T>(string endpoint, WWWForm form, ApiCallback<T> callback, bool requireAuth)
        {
            using (UnityWebRequest www = UnityWebRequest.Post(endpoint, form))
            {
                SetHeaders(www, requireAuth, false);
                
                yield return www.SendWebRequest();
                
                HandleResponse(www, callback);
            }
        }
        #endregion

        #region PATCH Requests
        public void Patch<T>(string endpoint, object data, ApiCallback<T> callback, bool requireAuth = true)
        {
            StartCoroutine(PatchRequest(endpoint, data, callback, requireAuth));
        }

        private IEnumerator PatchRequest<T>(string endpoint, object data, ApiCallback<T> callback, bool requireAuth)
        {
            string jsonData = data != null ? JsonUtility.ToJson(data) : "";
            
            using (UnityWebRequest www = UnityWebRequest.Post(endpoint, jsonData, "application/json"))
            {
                www.method = "PATCH";
                SetHeaders(www, requireAuth);
                
                yield return www.SendWebRequest();
                
                HandleResponse(www, callback);
            }
        }
        #endregion

        #region PUT Requests
        public void Put<T>(string endpoint, object data, ApiCallback<T> callback, bool requireAuth = true)
        {
            StartCoroutine(PutRequest(endpoint, data, callback, requireAuth));
        }

        private IEnumerator PutRequest<T>(string endpoint, object data, ApiCallback<T> callback, bool requireAuth)
        {
            string jsonData = JsonUtility.ToJson(data);
            
            using (UnityWebRequest www = UnityWebRequest.Put(endpoint, Encoding.UTF8.GetBytes(jsonData)))
            {
                SetHeaders(www, requireAuth);
                
                yield return www.SendWebRequest();
                
                HandleResponse(www, callback);
            }
        }
        #endregion

        #region DELETE Requests
        public void Delete<T>(string endpoint, ApiCallback<T> callback, bool requireAuth = true)
        {
            StartCoroutine(DeleteRequest(endpoint, callback, requireAuth));
        }

        private IEnumerator DeleteRequest<T>(string endpoint, ApiCallback<T> callback, bool requireAuth)
        {
            using (UnityWebRequest www = UnityWebRequest.Delete(endpoint))
            {
                www.downloadHandler = new DownloadHandlerBuffer();
                SetHeaders(www, requireAuth);
                
                yield return www.SendWebRequest();
                
                HandleResponse(www, callback);
            }
        }
        #endregion

        #region Helper Methods
        private void SetHeaders(UnityWebRequest www, bool requireAuth, bool setContentType = true)
        {
            if (setContentType)
            {
                www.SetRequestHeader("Content-Type", "application/json");
            }
            
            if (requireAuth && !string.IsNullOrEmpty(ApiConfig.AuthToken))
            {
                www.SetRequestHeader("Authorization", $"Bearer {ApiConfig.AuthToken}");
            }
        }

        private void HandleResponse<T>(UnityWebRequest www, ApiCallback<T> callback)
        {
            if (www.result == UnityWebRequest.Result.Success)
            {
                string authHeader = www.GetResponseHeader("Authorization");
                if (!string.IsNullOrEmpty(authHeader))
                {
                    string token = authHeader.Replace("Bearer ", "");
                    ApiConfig.SaveToken(token);
                    Debug.Log("Token received and saved");
                }

                try
                {
                    T response = JsonUtility.FromJson<T>(www.downloadHandler.text);
                    callback?.Invoke(true, response, null);
                }
                catch (Exception e)
                {
                    Debug.LogError($"Failed to parse response: {e.Message}");
                    Debug.LogError($"Response text: {www.downloadHandler.text}");
                    callback?.Invoke(false, default(T), "Failed to parse response");
                }
            }
            else
            {
                string errorMessage = GetErrorMessage(www);
                Debug.LogError($"API Error: {errorMessage}");
                Debug.LogError($"Response: {www.downloadHandler?.text}");
                
                if (www.responseCode == 401)
                {
                    ApiConfig.ClearToken();
                    NotifyUnauthorized();
                }
                
                callback?.Invoke(false, default(T), errorMessage);
            }
        }

        private string GetErrorMessage(UnityWebRequest www)
        {
            if (!string.IsNullOrEmpty(www.downloadHandler?.text))
            {
                try
                {
                    var error = JsonUtility.FromJson<ApiError>(www.downloadHandler.text);
                    if (!string.IsNullOrEmpty(error.error))
                        return error.error;
                    if (!string.IsNullOrEmpty(error.message))
                        return error.message;
                }
                catch { }
            }

            switch (www.responseCode)
            {
                case 401:
                    return "Authentication failed. Please login again.";
                case 404:
                    return "Resource not found.";
                case 422:
                    return "Validation failed. Please check your input.";
                case 500:
                    return "Server error. Please try again later.";
                default:
                    return www.error ?? "Unknown error occurred";
            }
        }

        private void NotifyUnauthorized()
        {
            Debug.LogWarning("Session expired. Redirecting to login...");
        }
        #endregion

        [Serializable]
        private class ApiError
        {
            public string error;
            public string message;
            public string[] errors;
        }
    }
}