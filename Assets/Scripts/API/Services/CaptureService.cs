using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using PokeClone.API.Models;

namespace PokeClone.API.Services
{
    public class CaptureService : MonoBehaviour
    {
        private static CaptureService instance;
        public static CaptureService Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject go = new GameObject("CaptureService");
                    instance = go.AddComponent<CaptureService>();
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

        public void GetAllCaptures(Action<bool, Capture[]> callback)
        {
            ApiClient.Instance.Get<CapturesResponse>(
                ApiConfig.Endpoints.Captures.List,
                (success, response, error) =>
                {
                    if (success)
                    {
                        callback?.Invoke(true, response.captures);
                    }
                    else
                    {
                        Debug.LogError($"Failed to get captures: {error}");
                        callback?.Invoke(false, null);
                    }
                }
            );
        }

        public void GetCapture(int id, Action<bool, Capture> callback)
        {
            ApiClient.Instance.Get<CaptureResponse>(
                ApiConfig.Endpoints.Captures.Get(id),
                (success, response, error) =>
                {
                    if (success)
                    {
                        callback?.Invoke(true, response.capture);
                    }
                    else
                    {
                        Debug.LogError($"Failed to get capture {id}: {error}");
                        callback?.Invoke(false, null);
                    }
                }
            );
        }

        public void UploadCapture(Texture2D photo, string title, string description, 
            float? latitude, float? longitude, Action<bool, Capture> callback)
        {
            StartCoroutine(UploadCaptureCoroutine(photo, title, description, latitude, longitude, callback));
        }

        private IEnumerator UploadCaptureCoroutine(Texture2D photo, string title, string description,
            float? latitude, float? longitude, Action<bool, Capture> callback)
        {
            byte[] photoBytes = photo.EncodeToPNG();
            
            if (photoBytes.Length > 1024 * 1024)
            {
                photoBytes = CompressImage(photo, 1024 * 1024);
            }

            WWWForm form = new WWWForm();
            form.AddBinaryData("photo", photoBytes, "capture.png", "image/png");
            
            if (!string.IsNullOrEmpty(title))
                form.AddField("title", title);
            
            if (!string.IsNullOrEmpty(description))
                form.AddField("description", description);
            
            if (latitude.HasValue)
                form.AddField("latitude", latitude.Value.ToString());
            
            if (longitude.HasValue)
                form.AddField("longitude", longitude.Value.ToString());
            
            form.AddField("captured_at", DateTime.Now.ToString("yyyy-MM-dd'T'HH:mm:ss'Z'"));

            ApiClient.Instance.PostForm<CreateCaptureResponse>(
                ApiConfig.Endpoints.Captures.Create,
                form,
                (success, response, error) =>
                {
                    if (success)
                    {
                        Debug.Log($"Capture uploaded successfully: {response.message}");
                        callback?.Invoke(true, response.capture);
                    }
                    else
                    {
                        Debug.LogError($"Failed to upload capture: {error}");
                        callback?.Invoke(false, null);
                    }
                }
            );

            yield return null;
        }

        public void UpdateCapture(int id, string title, string description, Action<bool, Capture> callback)
        {
            var request = new UpdateCaptureRequest
            {
                title = title,
                description = description
            };

            ApiClient.Instance.Patch<UpdateCaptureResponse>(
                ApiConfig.Endpoints.Captures.Update(id),
                request,
                (success, response, error) =>
                {
                    if (success)
                    {
                        callback?.Invoke(true, response.capture);
                    }
                    else
                    {
                        Debug.LogError($"Failed to update capture {id}: {error}");
                        callback?.Invoke(false, null);
                    }
                }
            );
        }

        public void DeleteCapture(int id, Action<bool> callback)
        {
            ApiClient.Instance.Delete<DeleteCaptureResponse>(
                ApiConfig.Endpoints.Captures.Delete(id),
                (success, response, error) =>
                {
                    if (success)
                    {
                        Debug.Log($"Capture {id} deleted successfully");
                        callback?.Invoke(true);
                    }
                    else
                    {
                        Debug.LogError($"Failed to delete capture {id}: {error}");
                        callback?.Invoke(false);
                    }
                }
            );
        }

        private byte[] CompressImage(Texture2D source, int maxSize)
        {
            int quality = 90;
            byte[] result = source.EncodeToJPG(quality);
            
            while (result.Length > maxSize && quality > 10)
            {
                quality -= 10;
                result = source.EncodeToJPG(quality);
            }
            
            if (result.Length > maxSize)
            {
                int newWidth = Mathf.FloorToInt(source.width * 0.75f);
                int newHeight = Mathf.FloorToInt(source.height * 0.75f);
                
                Texture2D resized = ResizeTexture(source, newWidth, newHeight);
                result = resized.EncodeToJPG(quality);
                Destroy(resized);
            }
            
            return result;
        }

        private Texture2D ResizeTexture(Texture2D source, int targetWidth, int targetHeight)
        {
            Texture2D result = new Texture2D(targetWidth, targetHeight, source.format, false);
            Color[] pixels = result.GetPixels(0);
            
            float incX = 1.0f / targetWidth;
            float incY = 1.0f / targetHeight;
            
            for (int i = 0; i < pixels.Length; i++)
            {
                float x = incX * (i % targetWidth);
                float y = incY * (Mathf.Floor(i / targetWidth));
                pixels[i] = source.GetPixelBilinear(x, y);
            }
            
            result.SetPixels(pixels, 0);
            result.Apply();
            return result;
        }
    }
}