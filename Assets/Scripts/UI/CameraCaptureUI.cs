using UnityEngine;
using UnityEngine.UI;
using TMPro;
using PokeClone.Core;
using PokeClone.API.Services;
using System.Collections;

namespace PokeClone.UI
{
    public class CameraCaptureUI : MonoBehaviour
    {
        [Header("Camera")]
        [SerializeField] private RawImage cameraDisplay;
        [SerializeField] private AspectRatioFitter aspectRatioFitter;
        
        [Header("UI Controls")]
        [SerializeField] private Button captureButton;
        [SerializeField] private Button switchCameraButton;
        [SerializeField] private Button backButton;
        [SerializeField] private Button uploadButton;
        [SerializeField] private Button retakeButton;
        
        [Header("Preview")]
        [SerializeField] private GameObject previewPanel;
        [SerializeField] private RawImage previewImage;
        [SerializeField] private TMP_InputField titleInput;
        [SerializeField] private TMP_InputField descriptionInput;
        
        [Header("UI Elements")]
        [SerializeField] private GameObject cameraPanel;
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private TMP_Text statusText;
        [SerializeField] private TMP_Text errorText;
        
        private WebCamTexture webCamTexture;
        private Texture2D capturedPhoto;
        private int currentCameraIndex = 0;
        private WebCamDevice[] devices;
        private bool isProcessing = false;

        private void Start()
        {
            FindUIElements();
            SetupButtons();
            StartCamera();
            
            if (previewPanel != null)
                previewPanel.SetActive(false);
            if (loadingPanel != null)
                loadingPanel.SetActive(false);
        }

        private void FindUIElements()
        {
            // Auto-find UI elements if not assigned
            if (cameraDisplay == null)
                cameraDisplay = GameObject.Find("CameraDisplay")?.GetComponent<RawImage>();
            if (aspectRatioFitter == null && cameraDisplay != null)
                aspectRatioFitter = cameraDisplay.GetComponent<AspectRatioFitter>();
            
            if (cameraPanel == null)
                cameraPanel = GameObject.Find("CameraPanel");
            if (previewPanel == null)
                previewPanel = GameObject.Find("PreviewPanel");
            if (loadingPanel == null)
                loadingPanel = GameObject.Find("LoadingPanel");
            
            // Debug log to see what we found
            Debug.Log($"FindUIElements - cameraPanel: {cameraPanel != null}, previewPanel: {previewPanel != null}, loadingPanel: {loadingPanel != null}");
            
            // Try to re-find PreviewPanel after it's been null
            if (previewPanel == null)
            {
                // Try to find in all root objects
                foreach (GameObject obj in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
                {
                    Transform found = obj.transform.Find("PreviewPanel");
                    if (found != null)
                    {
                        previewPanel = found.gameObject;
                        Debug.Log($"Found PreviewPanel as child of {obj.name}");
                        break;
                    }
                    
                    // Check if it's under Canvas
                    if (obj.name == "Canvas")
                    {
                        found = obj.transform.Find("PreviewPanel");
                        if (found != null)
                        {
                            previewPanel = found.gameObject;
                            Debug.Log("Found PreviewPanel under Canvas");
                            break;
                        }
                    }
                }
            }
            
            if (captureButton == null)
                captureButton = GameObject.Find("CaptureButton")?.GetComponent<Button>();
            if (switchCameraButton == null)
                switchCameraButton = GameObject.Find("SwitchCameraButton")?.GetComponent<Button>();
            if (backButton == null)
                backButton = GameObject.Find("BackButton")?.GetComponent<Button>();
            if (uploadButton == null)
            {
                uploadButton = GameObject.Find("UploadButton")?.GetComponent<Button>();
                if (uploadButton == null && previewPanel != null)
                {
                    Transform found = previewPanel.transform.Find("UploadButton");
                    if (found != null)
                        uploadButton = found.GetComponent<Button>();
                }
            }
            if (retakeButton == null)
            {
                retakeButton = GameObject.Find("RetakeButton")?.GetComponent<Button>();
                if (retakeButton == null && previewPanel != null)
                {
                    Transform found = previewPanel.transform.Find("RetakeButton");
                    if (found != null)
                        retakeButton = found.GetComponent<Button>();
                }
            }
            
            if (previewImage == null)
            {
                previewImage = GameObject.Find("PreviewImage")?.GetComponent<RawImage>();
                
                // If still not found, try to find it under PreviewPanel
                if (previewImage == null && previewPanel != null)
                {
                    Transform previewImageTransform = previewPanel.transform.Find("PreviewImage");
                    if (previewImageTransform != null)
                    {
                        previewImage = previewImageTransform.GetComponent<RawImage>();
                        Debug.Log("Found PreviewImage under PreviewPanel");
                    }
                }
            }
            if (titleInput == null)
            {
                titleInput = GameObject.Find("TitleInput")?.GetComponent<TMP_InputField>();
                if (titleInput == null && previewPanel != null)
                {
                    Transform found = previewPanel.transform.Find("TitleInput");
                    if (found != null)
                        titleInput = found.GetComponent<TMP_InputField>();
                }
            }
            if (descriptionInput == null)
            {
                descriptionInput = GameObject.Find("DescriptionInput")?.GetComponent<TMP_InputField>();
                if (descriptionInput == null && previewPanel != null)
                {
                    Transform found = previewPanel.transform.Find("DescriptionInput");
                    if (found != null)
                        descriptionInput = found.GetComponent<TMP_InputField>();
                }
            }
            
            if (statusText == null)
                statusText = GameObject.Find("StatusText")?.GetComponent<TMP_Text>();
            if (errorText == null)
                errorText = GameObject.Find("ErrorText")?.GetComponent<TMP_Text>();
        }

        private void SetupButtons()
        {
            if (captureButton != null)
                captureButton.onClick.AddListener(OnCaptureClicked);
            
            if (switchCameraButton != null)
                switchCameraButton.onClick.AddListener(OnSwitchCameraClicked);
            
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
            
            if (uploadButton != null)
                uploadButton.onClick.AddListener(OnUploadClicked);
            
            if (retakeButton != null)
                retakeButton.onClick.AddListener(OnRetakeClicked);
        }

        private void StartCamera()
        {
            devices = WebCamTexture.devices;
            
            if (devices.Length == 0)
            {
                ShowError("No camera detected!");
                Debug.LogError("No cameras found");
                return;
            }
            
            // Try to start with back camera on mobile
            for (int i = 0; i < devices.Length; i++)
            {
                if (!devices[i].isFrontFacing)
                {
                    currentCameraIndex = i;
                    break;
                }
            }
            
            StartCameraWithDevice(devices[currentCameraIndex]);
            
            // Hide switch camera button if only one camera
            if (switchCameraButton != null)
                switchCameraButton.gameObject.SetActive(devices.Length > 1);
        }

        private void StartCameraWithDevice(WebCamDevice device)
        {
            if (webCamTexture != null && webCamTexture.isPlaying)
            {
                webCamTexture.Stop();
            }
            
            // Create webcam texture with device
            webCamTexture = new WebCamTexture(device.name, Screen.width, Screen.height, 30);
            
            if (cameraDisplay != null)
            {
                cameraDisplay.texture = webCamTexture;
                
                // Set aspect ratio
                if (aspectRatioFitter != null)
                {
                    float videoRatio = (float)webCamTexture.width / (float)webCamTexture.height;
                    aspectRatioFitter.aspectRatio = videoRatio;
                }
            }
            
            webCamTexture.Play();
            Debug.Log($"Started camera: {device.name}");
        }

        private void OnCaptureClicked()
        {
            if (isProcessing) return;
            
            Debug.Log("Capture button clicked");
            
            if (webCamTexture == null || !webCamTexture.isPlaying)
            {
                ShowError("Camera not ready");
                return;
            }
            
            Debug.Log($"Capturing photo from camera: {webCamTexture.width}x{webCamTexture.height}");
            
            // Capture the photo
            capturedPhoto = new Texture2D(webCamTexture.width, webCamTexture.height);
            capturedPhoto.SetPixels(webCamTexture.GetPixels());
            
            // Flip if front camera (mirror effect)
            if (devices.Length > 0 && currentCameraIndex < devices.Length && devices[currentCameraIndex].isFrontFacing)
            {
                FlipTexture(capturedPhoto);
            }
            
            capturedPhoto.Apply();
            
            Debug.Log("Photo captured, showing preview");
            
            // Show preview
            ShowPreview();
        }

        private void FlipTexture(Texture2D texture)
        {
            Color[] pixels = texture.GetPixels();
            Color[] flipped = new Color[pixels.Length];
            int width = texture.width;
            int height = texture.height;
            
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    flipped[x + y * width] = pixels[(width - 1 - x) + y * width];
                }
            }
            
            texture.SetPixels(flipped);
        }

        private void ShowPreview()
        {
            Debug.Log($"ShowPreview - cameraPanel: {cameraPanel != null}, previewPanel: {previewPanel != null}");
            
            if (cameraPanel != null)
            {
                cameraPanel.SetActive(false);
                Debug.Log("Camera panel hidden");
            }
            
            if (previewPanel != null)
            {
                previewPanel.SetActive(true);
                Debug.Log("Preview panel shown");
                
                if (previewImage != null && capturedPhoto != null)
                {
                    previewImage.texture = capturedPhoto;
                    Debug.Log($"Preview image set with texture: {capturedPhoto.width}x{capturedPhoto.height}");
                }
                else
                {
                    Debug.LogError($"previewImage: {previewImage != null}, capturedPhoto: {capturedPhoto != null}");
                }
                
                // Clear inputs
                if (titleInput != null)
                    titleInput.text = "";
                if (descriptionInput != null)
                    descriptionInput.text = "";
            }
            else
            {
                Debug.LogError("Preview panel is null!");
                ShowError("Preview panel not found");
            }
            
            // Stop camera to save battery
            if (webCamTexture != null)
            {
                webCamTexture.Stop();
                Debug.Log("Camera stopped");
            }
        }

        private void OnRetakeClicked()
        {
            if (cameraPanel != null)
                cameraPanel.SetActive(true);
            
            if (previewPanel != null)
                previewPanel.SetActive(false);
            
            // Restart camera
            if (webCamTexture != null)
                webCamTexture.Play();
        }

        private void OnUploadClicked()
        {
            if (isProcessing || capturedPhoto == null) return;
            
            string title = titleInput != null ? titleInput.text.Trim() : "";
            string description = descriptionInput != null ? descriptionInput.text.Trim() : "";
            
            if (string.IsNullOrEmpty(title))
            {
                ShowError("Please enter a title");
                return;
            }
            
            StartCoroutine(UploadCapture(title, description));
        }

        private IEnumerator UploadCapture(string title, string description)
        {
            isProcessing = true;
            SetLoadingState(true, "Uploading photo...");
            
            // Get location (mock for now)
            float latitude = 37.7749f;
            float longitude = -122.4194f;
            
            CaptureService.Instance.UploadCapture(
                capturedPhoto, 
                title, 
                description, 
                latitude, 
                longitude,
                (success, capture) =>
                {
                    isProcessing = false;
                    SetLoadingState(false);
                    
                    if (success)
                    {
                        ShowSuccess("Photo uploaded successfully!");
                        Debug.Log($"Capture uploaded: {capture.id}");
                        
                        // Wait a bit then go back to main hub
                        StartCoroutine(ReturnToMainHub());
                    }
                    else
                    {
                        ShowError("Failed to upload photo");
                    }
                }
            );
            
            yield return null;
        }

        private IEnumerator ReturnToMainHub()
        {
            yield return new WaitForSeconds(2f);
            SceneNavigator.Instance.LoadMainHub();
        }

        private void OnSwitchCameraClicked()
        {
            if (devices.Length <= 1) return;
            
            currentCameraIndex = (currentCameraIndex + 1) % devices.Length;
            StartCameraWithDevice(devices[currentCameraIndex]);
            
            Debug.Log($"Switched to camera: {devices[currentCameraIndex].name}");
        }

        private void OnBackClicked()
        {
            if (isProcessing) return;
            SceneNavigator.Instance.GoBack();
        }

        private void SetLoadingState(bool loading, string message = "")
        {
            if (loadingPanel != null)
                loadingPanel.SetActive(loading);
            
            if (statusText != null)
            {
                statusText.text = message;
                statusText.gameObject.SetActive(loading);
            }
            
            // Disable buttons during loading
            if (uploadButton != null)
                uploadButton.interactable = !loading;
            if (retakeButton != null)
                retakeButton.interactable = !loading;
            if (backButton != null)
                backButton.interactable = !loading;
        }

        private void ShowError(string message)
        {
            if (errorText != null)
            {
                errorText.text = message;
                errorText.color = Color.red;
                errorText.gameObject.SetActive(true);
            }
            Debug.LogError($"Camera Error: {message}");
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

        private void OnDestroy()
        {
            if (webCamTexture != null && webCamTexture.isPlaying)
            {
                webCamTexture.Stop();
            }
            
            // Clean up listeners
            if (captureButton != null)
                captureButton.onClick.RemoveListener(OnCaptureClicked);
            if (switchCameraButton != null)
                switchCameraButton.onClick.RemoveListener(OnSwitchCameraClicked);
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
            if (uploadButton != null)
                uploadButton.onClick.RemoveListener(OnUploadClicked);
            if (retakeButton != null)
                retakeButton.onClick.RemoveListener(OnRetakeClicked);
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (!pauseStatus && webCamTexture != null && cameraPanel != null && cameraPanel.activeSelf)
            {
                webCamTexture.Play();
            }
            else if (webCamTexture != null)
            {
                webCamTexture.Pause();
            }
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (hasFocus && webCamTexture != null && cameraPanel != null && cameraPanel.activeSelf)
            {
                webCamTexture.Play();
            }
        }
    }
}