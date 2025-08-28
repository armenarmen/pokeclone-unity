using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

namespace PokeClone.Editor
{
    public class SceneSetupHelper : EditorWindow
    {
        [MenuItem("PokeClone/Setup Test Scenes")]
        public static void ShowWindow()
        {
            GetWindow<SceneSetupHelper>("Scene Setup Helper");
        }

        [MenuItem("PokeClone/Quick Setup/Create Login Scene")]
        public static void CreateLoginScene()
        {
            // Create new scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "LoginScene";
            
            // Set up camera
            var camera = Camera.main;
            if (camera != null)
            {
                camera.backgroundColor = new Color(0.2f, 0.3f, 0.4f);
                camera.orthographic = false;
            }

            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Create EventSystem
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // Create Login Panel
            GameObject loginPanel = new GameObject("LoginPanel");
            loginPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = loginPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.3f, 0.3f);
            panelRect.anchorMax = new Vector2(0.7f, 0.7f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            
            Image panelImage = loginPanel.AddComponent<Image>();
            panelImage.color = new Color(1f, 1f, 1f, 0.95f);

            // Add CanvasGroup for animations
            CanvasGroup canvasGroup = loginPanel.AddComponent<CanvasGroup>();

            // Create Title
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(loginPanel.transform, false);
            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "PokeClone Login";
            titleText.fontSize = 36;
            titleText.alignment = TextAlignmentOptions.Center;
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.8f);
            titleRect.anchorMax = new Vector2(1, 0.95f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            // Create Email Input
            GameObject emailObj = CreateInputField("EmailInput", loginPanel.transform, 
                new Vector2(0.1f, 0.55f), new Vector2(0.9f, 0.65f), "Email...");

            // Create Password Input
            GameObject passwordObj = CreateInputField("PasswordInput", loginPanel.transform,
                new Vector2(0.1f, 0.4f), new Vector2(0.9f, 0.5f), "Password...");
            passwordObj.GetComponent<TMP_InputField>().contentType = TMP_InputField.ContentType.Password;

            // Create Login Button
            GameObject loginBtnObj = CreateButton("LoginButton", loginPanel.transform,
                new Vector2(0.2f, 0.25f), new Vector2(0.8f, 0.35f), "LOGIN");

            // Create Signup Button
            GameObject signupBtnObj = CreateButton("SignupButton", loginPanel.transform,
                new Vector2(0.2f, 0.1f), new Vector2(0.8f, 0.2f), "SIGN UP");

            // Create Error Text
            GameObject errorObj = new GameObject("ErrorText");
            errorObj.transform.SetParent(loginPanel.transform, false);
            TextMeshProUGUI errorText = errorObj.AddComponent<TextMeshProUGUI>();
            errorText.text = "";
            errorText.fontSize = 14;
            errorText.color = Color.red;
            errorText.alignment = TextAlignmentOptions.Center;
            RectTransform errorRect = errorObj.GetComponent<RectTransform>();
            errorRect.anchorMin = new Vector2(0.1f, 0.05f);
            errorRect.anchorMax = new Vector2(0.9f, 0.1f);
            errorRect.offsetMin = Vector2.zero;
            errorRect.offsetMax = Vector2.zero;

            // Create Loading Panel
            GameObject loadingPanel = new GameObject("LoadingPanel");
            loadingPanel.transform.SetParent(canvas.transform, false);
            RectTransform loadingRect = loadingPanel.AddComponent<RectTransform>();
            loadingRect.anchorMin = Vector2.zero;
            loadingRect.anchorMax = Vector2.one;
            loadingRect.offsetMin = Vector2.zero;
            loadingRect.offsetMax = Vector2.zero;
            Image loadingBg = loadingPanel.AddComponent<Image>();
            loadingBg.color = new Color(0, 0, 0, 0.5f);
            loadingPanel.SetActive(false);

            // Add SimpleLoginUI script (no animation dependencies)
            GameObject loginManager = new GameObject("LoginManager");
            var loginUI = loginManager.AddComponent<UI.SimpleLoginUI>();

            // Save the scene
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/LoginScene.unity");
            
            Debug.Log("Login Scene created successfully! Saved to Assets/Scenes/LoginScene.unity");
        }

        [MenuItem("PokeClone/Quick Setup/Create Splash Scene")]
        public static void CreateSplashScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "SplashScene";
            
            // Set up camera
            var camera = Camera.main;
            if (camera != null)
            {
                camera.backgroundColor = new Color(0.1f, 0.2f, 0.3f);
            }

            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Create Logo/Title
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(canvas.transform, false);
            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "PokeClone";
            titleText.fontSize = 72;
            titleText.alignment = TextAlignmentOptions.Center;
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.2f, 0.5f);
            titleRect.anchorMax = new Vector2(0.8f, 0.7f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            // Create Status Text
            GameObject statusObj = new GameObject("StatusText");
            statusObj.transform.SetParent(canvas.transform, false);
            TextMeshProUGUI statusText = statusObj.AddComponent<TextMeshProUGUI>();
            statusText.text = "Loading...";
            statusText.fontSize = 18;
            statusText.alignment = TextAlignmentOptions.Center;
            RectTransform statusRect = statusObj.GetComponent<RectTransform>();
            statusRect.anchorMin = new Vector2(0.3f, 0.3f);
            statusRect.anchorMax = new Vector2(0.7f, 0.4f);
            statusRect.offsetMin = Vector2.zero;
            statusRect.offsetMax = Vector2.zero;

            // Create Progress Bar Background
            GameObject progressBgObj = new GameObject("ProgressBarBg");
            progressBgObj.transform.SetParent(canvas.transform, false);
            Image progressBg = progressBgObj.AddComponent<Image>();
            progressBg.color = new Color(0.2f, 0.2f, 0.2f, 1f);
            RectTransform progressBgRect = progressBgObj.GetComponent<RectTransform>();
            progressBgRect.anchorMin = new Vector2(0.25f, 0.25f);
            progressBgRect.anchorMax = new Vector2(0.75f, 0.28f);
            progressBgRect.offsetMin = Vector2.zero;
            progressBgRect.offsetMax = Vector2.zero;

            // Create Progress Bar Fill
            GameObject progressFillObj = new GameObject("ProgressBarFill");
            progressFillObj.transform.SetParent(progressBgObj.transform, false);
            Image progressFill = progressFillObj.AddComponent<Image>();
            progressFill.color = new Color(0.2f, 0.8f, 0.2f, 1f);
            progressFill.type = Image.Type.Filled;
            progressFill.fillMethod = Image.FillMethod.Horizontal;
            progressFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            RectTransform progressFillRect = progressFillObj.GetComponent<RectTransform>();
            progressFillRect.anchorMin = Vector2.zero;
            progressFillRect.anchorMax = Vector2.one;
            progressFillRect.offsetMin = Vector2.zero;
            progressFillRect.offsetMax = Vector2.zero;

            // Add AppInitializer
            GameObject initManager = new GameObject("AppInitializer");
            var initializer = initManager.AddComponent<Core.AppInitializer>();

            // Save the scene
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/SplashScene.unity");
            
            Debug.Log("Splash Scene created successfully! Saved to Assets/Scenes/SplashScene.unity");
        }

        [MenuItem("PokeClone/Fix/Fix EventSystem Input Module")]
        public static void FixEventSystemInputModule()
        {
            var eventSystem = GameObject.Find("EventSystem");
            if (eventSystem == null)
            {
                Debug.LogError("No EventSystem found in scene!");
                return;
            }

            // Remove StandaloneInputModule if it exists
            var standaloneModule = eventSystem.GetComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            if (standaloneModule != null)
            {
                DestroyImmediate(standaloneModule);
                Debug.Log("Removed StandaloneInputModule");
            }

            // Check for InputSystemUIInputModule
            var inputSystemModule = eventSystem.GetComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            if (inputSystemModule == null)
            {
                // Add InputSystemUIInputModule
                eventSystem.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
                Debug.Log("Added InputSystemUIInputModule");
            }

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            Debug.Log("EventSystem fixed! Save the scene to keep changes.");
        }

        [MenuItem("PokeClone/Quick Setup/Create Camera Capture Scene")]
        public static void CreateCameraCaptureScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "CameraCaptureScene";
            
            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Create EventSystem
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // Create Camera UI Manager
            GameObject managerObj = new GameObject("CameraCaptureManager");
            managerObj.AddComponent<UI.CameraCaptureUI>();

            // Create Camera Panel
            GameObject cameraPanel = new GameObject("CameraPanel");
            cameraPanel.transform.SetParent(canvas.transform, false);
            RectTransform cameraPanelRect = cameraPanel.AddComponent<RectTransform>();
            cameraPanelRect.anchorMin = Vector2.zero;
            cameraPanelRect.anchorMax = Vector2.one;
            cameraPanelRect.offsetMin = Vector2.zero;
            cameraPanelRect.offsetMax = Vector2.zero;

            // Create Camera Display
            GameObject cameraDisplay = new GameObject("CameraDisplay");
            cameraDisplay.transform.SetParent(cameraPanel.transform, false);
            RawImage rawImage = cameraDisplay.AddComponent<RawImage>();
            AspectRatioFitter aspectFitter = cameraDisplay.AddComponent<AspectRatioFitter>();
            aspectFitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
            RectTransform displayRect = cameraDisplay.GetComponent<RectTransform>();
            displayRect.anchorMin = new Vector2(0.1f, 0.2f);
            displayRect.anchorMax = new Vector2(0.9f, 0.8f);
            displayRect.offsetMin = Vector2.zero;
            displayRect.offsetMax = Vector2.zero;

            // Create Capture Button
            GameObject captureBtn = CreateButton("CaptureButton", cameraPanel.transform,
                new Vector2(0.35f, 0.05f), new Vector2(0.65f, 0.15f), "CAPTURE");
            
            // Create Switch Camera Button
            GameObject switchBtn = CreateButton("SwitchCameraButton", cameraPanel.transform,
                new Vector2(0.7f, 0.85f), new Vector2(0.95f, 0.95f), "Switch");

            // Create Back Button
            GameObject backBtn = CreateButton("BackButton", cameraPanel.transform,
                new Vector2(0.05f, 0.85f), new Vector2(0.25f, 0.95f), "Back");

            // Create Preview Panel
            GameObject previewPanel = new GameObject("PreviewPanel");
            previewPanel.transform.SetParent(canvas.transform, false);
            RectTransform previewRect = previewPanel.AddComponent<RectTransform>();
            previewRect.anchorMin = Vector2.zero;
            previewRect.anchorMax = Vector2.one;
            previewRect.offsetMin = Vector2.zero;
            previewRect.offsetMax = Vector2.zero;
            Image previewBg = previewPanel.AddComponent<Image>();
            previewBg.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            previewPanel.SetActive(false);

            // Create Preview Image
            GameObject previewImage = new GameObject("PreviewImage");
            previewImage.transform.SetParent(previewPanel.transform, false);
            RawImage previewRaw = previewImage.AddComponent<RawImage>();
            RectTransform previewImageRect = previewImage.GetComponent<RectTransform>();
            previewImageRect.anchorMin = new Vector2(0.1f, 0.35f);
            previewImageRect.anchorMax = new Vector2(0.9f, 0.75f);
            previewImageRect.offsetMin = Vector2.zero;
            previewImageRect.offsetMax = Vector2.zero;

            // Create Title Input
            GameObject titleInput = CreateInputField("TitleInput", previewPanel.transform,
                new Vector2(0.1f, 0.25f), new Vector2(0.9f, 0.3f), "Title...");

            // Create Description Input
            GameObject descInput = CreateInputField("DescriptionInput", previewPanel.transform,
                new Vector2(0.1f, 0.15f), new Vector2(0.9f, 0.2f), "Description...");

            // Create Upload Button
            GameObject uploadBtn = CreateButton("UploadButton", previewPanel.transform,
                new Vector2(0.55f, 0.05f), new Vector2(0.9f, 0.1f), "UPLOAD");

            // Create Retake Button
            GameObject retakeBtn = CreateButton("RetakeButton", previewPanel.transform,
                new Vector2(0.1f, 0.05f), new Vector2(0.45f, 0.1f), "RETAKE");

            // Create Loading Panel
            GameObject loadingPanel = new GameObject("LoadingPanel");
            loadingPanel.transform.SetParent(canvas.transform, false);
            RectTransform loadingRect = loadingPanel.AddComponent<RectTransform>();
            loadingRect.anchorMin = Vector2.zero;
            loadingRect.anchorMax = Vector2.one;
            loadingRect.offsetMin = Vector2.zero;
            loadingRect.offsetMax = Vector2.zero;
            Image loadingBg = loadingPanel.AddComponent<Image>();
            loadingBg.color = new Color(0, 0, 0, 0.8f);
            
            GameObject statusText = new GameObject("StatusText");
            statusText.transform.SetParent(loadingPanel.transform, false);
            TextMeshProUGUI status = statusText.AddComponent<TextMeshProUGUI>();
            status.text = "Loading...";
            status.fontSize = 24;
            status.color = Color.white;
            status.alignment = TextAlignmentOptions.Center;
            RectTransform statusRect = statusText.GetComponent<RectTransform>();
            statusRect.anchorMin = new Vector2(0.2f, 0.45f);
            statusRect.anchorMax = new Vector2(0.8f, 0.55f);
            statusRect.offsetMin = Vector2.zero;
            statusRect.offsetMax = Vector2.zero;
            
            loadingPanel.SetActive(false);

            // Create Error Text
            GameObject errorObj = new GameObject("ErrorText");
            errorObj.transform.SetParent(canvas.transform, false);
            TextMeshProUGUI errorText = errorObj.AddComponent<TextMeshProUGUI>();
            errorText.text = "";
            errorText.fontSize = 18;
            errorText.color = Color.red;
            errorText.alignment = TextAlignmentOptions.Center;
            RectTransform errorRect = errorObj.GetComponent<RectTransform>();
            errorRect.anchorMin = new Vector2(0.1f, 0.9f);
            errorRect.anchorMax = new Vector2(0.9f, 0.98f);
            errorRect.offsetMin = Vector2.zero;
            errorRect.offsetMax = Vector2.zero;
            errorObj.SetActive(false);

            // Save the scene
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/CameraCaptureScene.unity");
            
            Debug.Log("Camera Capture Scene created successfully! Saved to Assets/Scenes/CameraCaptureScene.unity");
        }

        [MenuItem("PokeClone/Quick Setup/Create Signup Scene")]
        public static void CreateSignupScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "SignupScene";
            
            // Set up camera
            var camera = Camera.main;
            if (camera != null)
            {
                camera.backgroundColor = new Color(0.2f, 0.3f, 0.4f);
            }

            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Create EventSystem with InputSystem module
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // Create Signup Manager
            GameObject managerObj = new GameObject("SignupUIManager");
            managerObj.AddComponent<UI.SimpleSignupUI>();

            // Create Signup Panel
            GameObject signupPanel = new GameObject("SignupPanel");
            signupPanel.transform.SetParent(canvas.transform, false);
            RectTransform panelRect = signupPanel.AddComponent<RectTransform>();
            panelRect.anchorMin = new Vector2(0.25f, 0.2f);
            panelRect.anchorMax = new Vector2(0.75f, 0.8f);
            panelRect.offsetMin = Vector2.zero;
            panelRect.offsetMax = Vector2.zero;
            
            Image panelImage = signupPanel.AddComponent<Image>();
            panelImage.color = new Color(1f, 1f, 1f, 0.95f);

            // Create Title
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(signupPanel.transform, false);
            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "Create Account";
            titleText.fontSize = 36;
            titleText.alignment = TextAlignmentOptions.Center;
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0, 0.85f);
            titleRect.anchorMax = new Vector2(1, 0.95f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            // Create Email Input
            GameObject emailObj = CreateInputField("EmailInput", signupPanel.transform, 
                new Vector2(0.1f, 0.65f), new Vector2(0.9f, 0.75f), "Email...");

            // Create Password Input
            GameObject passwordObj = CreateInputField("PasswordInput", signupPanel.transform,
                new Vector2(0.1f, 0.5f), new Vector2(0.9f, 0.6f), "Password...");
            passwordObj.GetComponent<TMP_InputField>().contentType = TMP_InputField.ContentType.Password;

            // Create Confirm Password Input
            GameObject confirmPasswordObj = CreateInputField("ConfirmPasswordInput", signupPanel.transform,
                new Vector2(0.1f, 0.35f), new Vector2(0.9f, 0.45f), "Confirm Password...");
            confirmPasswordObj.GetComponent<TMP_InputField>().contentType = TMP_InputField.ContentType.Password;

            // Create Terms Toggle
            GameObject termsObj = new GameObject("TermsToggle");
            termsObj.transform.SetParent(signupPanel.transform, false);
            Toggle termsToggle = termsObj.AddComponent<Toggle>();
            RectTransform termsRect = termsObj.GetComponent<RectTransform>();
            termsRect.anchorMin = new Vector2(0.1f, 0.25f);
            termsRect.anchorMax = new Vector2(0.9f, 0.3f);
            termsRect.offsetMin = Vector2.zero;
            termsRect.offsetMax = Vector2.zero;

            // Create checkbox background
            GameObject checkBg = new GameObject("Background");
            checkBg.transform.SetParent(termsObj.transform, false);
            Image checkBgImage = checkBg.AddComponent<Image>();
            checkBgImage.color = Color.white;
            RectTransform checkBgRect = checkBg.GetComponent<RectTransform>();
            checkBgRect.anchorMin = new Vector2(0, 0);
            checkBgRect.anchorMax = new Vector2(0, 1);
            checkBgRect.sizeDelta = new Vector2(20, 20);
            checkBgRect.anchoredPosition = new Vector2(10, 0);

            // Create checkmark
            GameObject checkmark = new GameObject("Checkmark");
            checkmark.transform.SetParent(checkBg.transform, false);
            Image checkImage = checkmark.AddComponent<Image>();
            checkImage.color = Color.green;
            RectTransform checkRect = checkmark.GetComponent<RectTransform>();
            checkRect.anchorMin = new Vector2(0.2f, 0.2f);
            checkRect.anchorMax = new Vector2(0.8f, 0.8f);
            checkRect.offsetMin = Vector2.zero;
            checkRect.offsetMax = Vector2.zero;

            // Create label
            GameObject labelObj = new GameObject("Label");
            labelObj.transform.SetParent(termsObj.transform, false);
            TextMeshProUGUI labelText = labelObj.AddComponent<TextMeshProUGUI>();
            labelText.text = "I agree to the terms and conditions";
            labelText.fontSize = 14;
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0);
            labelRect.anchorMax = new Vector2(1, 1);
            labelRect.offsetMin = new Vector2(35, 0);
            labelRect.offsetMax = Vector2.zero;

            // Configure toggle
            termsToggle.targetGraphic = checkBgImage;
            termsToggle.graphic = checkImage;

            // Create Signup Button
            GameObject signupBtnObj = CreateButton("SignupButton", signupPanel.transform,
                new Vector2(0.2f, 0.15f), new Vector2(0.8f, 0.22f), "SIGN UP");

            // Create Login Button
            GameObject loginBtnObj = CreateButton("LoginButton", signupPanel.transform,
                new Vector2(0.2f, 0.08f), new Vector2(0.8f, 0.13f), "Already have account? Login");

            // Create Back Button
            GameObject backBtnObj = CreateButton("BackButton", signupPanel.transform,
                new Vector2(0.35f, 0.02f), new Vector2(0.65f, 0.07f), "Back");

            // Create Error Text
            GameObject errorObj = new GameObject("ErrorText");
            errorObj.transform.SetParent(signupPanel.transform, false);
            TextMeshProUGUI errorText = errorObj.AddComponent<TextMeshProUGUI>();
            errorText.text = "";
            errorText.fontSize = 14;
            errorText.color = Color.red;
            errorText.alignment = TextAlignmentOptions.Center;
            RectTransform errorRect = errorObj.GetComponent<RectTransform>();
            errorRect.anchorMin = new Vector2(0.1f, 0.78f);
            errorRect.anchorMax = new Vector2(0.9f, 0.83f);
            errorRect.offsetMin = Vector2.zero;
            errorRect.offsetMax = Vector2.zero;
            errorObj.SetActive(false);

            // Create Loading Panel
            GameObject loadingPanel = new GameObject("LoadingPanel");
            loadingPanel.transform.SetParent(canvas.transform, false);
            RectTransform loadingRect = loadingPanel.AddComponent<RectTransform>();
            loadingRect.anchorMin = Vector2.zero;
            loadingRect.anchorMax = Vector2.one;
            loadingRect.offsetMin = Vector2.zero;
            loadingRect.offsetMax = Vector2.zero;
            Image loadingBg = loadingPanel.AddComponent<Image>();
            loadingBg.color = new Color(0, 0, 0, 0.8f);
            loadingPanel.SetActive(false);

            // Save the scene
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/SignupScene.unity");
            
            Debug.Log("Signup Scene created successfully! Saved to Assets/Scenes/SignupScene.unity");
        }

        [MenuItem("PokeClone/Quick Setup/Create Collection Scene")]
        public static void CreateCollectionScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "CollectionScene";
            
            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            canvasObj.AddComponent<GraphicRaycaster>();

            // Create EventSystem
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();

            // Create Collection Manager
            GameObject managerObj = new GameObject("CollectionManager");
            managerObj.AddComponent<UI.CollectionUI>();

            // Create Header
            GameObject header = new GameObject("Header");
            header.transform.SetParent(canvas.transform, false);
            RectTransform headerRect = header.AddComponent<RectTransform>();
            headerRect.anchorMin = new Vector2(0, 0.9f);
            headerRect.anchorMax = new Vector2(1, 1);
            headerRect.offsetMin = Vector2.zero;
            headerRect.offsetMax = Vector2.zero;
            Image headerBg = header.AddComponent<Image>();
            headerBg.color = new Color(0.2f, 0.3f, 0.4f, 1f);

            // Title text
            GameObject titleObj = new GameObject("TitleText");
            titleObj.transform.SetParent(header.transform, false);
            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "My Collection";
            titleText.fontSize = 32;
            titleText.fontStyle = FontStyles.Bold;
            titleText.color = Color.white;
            titleText.alignment = TextAlignmentOptions.Center;
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.2f, 0);
            titleRect.anchorMax = new Vector2(0.8f, 1);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            // Stats text
            GameObject statsObj = new GameObject("StatsText");
            statsObj.transform.SetParent(header.transform, false);
            TextMeshProUGUI statsText = statsObj.AddComponent<TextMeshProUGUI>();
            statsText.text = "Total: 0 | Shiny: 0";
            statsText.fontSize = 18;
            statsText.color = Color.white;
            statsText.alignment = TextAlignmentOptions.MidlineRight;
            RectTransform statsRect = statsObj.GetComponent<RectTransform>();
            statsRect.anchorMin = new Vector2(0.7f, 0);
            statsRect.anchorMax = new Vector2(0.95f, 1);
            statsRect.offsetMin = Vector2.zero;
            statsRect.offsetMax = Vector2.zero;

            // Back button
            GameObject backBtn = CreateButton("BackButton", header.transform,
                new Vector2(0.02f, 0.2f), new Vector2(0.15f, 0.8f), "< Back");

            // Refresh button
            GameObject refreshBtn = CreateButton("RefreshButton", header.transform,
                new Vector2(0.85f, 0.2f), new Vector2(0.98f, 0.8f), "↻");

            // Create Filter Bar
            GameObject filterBar = new GameObject("FilterBar");
            filterBar.transform.SetParent(canvas.transform, false);
            RectTransform filterRect = filterBar.AddComponent<RectTransform>();
            filterRect.anchorMin = new Vector2(0, 0.82f);
            filterRect.anchorMax = new Vector2(1, 0.9f);
            filterRect.offsetMin = Vector2.zero;
            filterRect.offsetMax = Vector2.zero;
            Image filterBg = filterBar.AddComponent<Image>();
            filterBg.color = new Color(0.9f, 0.9f, 0.9f, 1f);

            // Shiny only toggle
            GameObject shinyToggle = new GameObject("ShinyOnlyToggle");
            shinyToggle.transform.SetParent(filterBar.transform, false);
            Toggle toggle = shinyToggle.AddComponent<Toggle>();
            RectTransform toggleRect = shinyToggle.GetComponent<RectTransform>();
            toggleRect.anchorMin = new Vector2(0.05f, 0.2f);
            toggleRect.anchorMax = new Vector2(0.25f, 0.8f);
            toggleRect.offsetMin = Vector2.zero;
            toggleRect.offsetMax = Vector2.zero;

            // Toggle background
            GameObject toggleBg = new GameObject("Background");
            toggleBg.transform.SetParent(shinyToggle.transform, false);
            Image toggleBgImg = toggleBg.AddComponent<Image>();
            toggleBgImg.color = Color.white;
            RectTransform toggleBgRect = toggleBg.GetComponent<RectTransform>();
            toggleBgRect.anchorMin = new Vector2(0, 0);
            toggleBgRect.anchorMax = new Vector2(0, 1);
            toggleBgRect.sizeDelta = new Vector2(30, 30);
            toggleBgRect.anchoredPosition = new Vector2(15, 0);

            // Toggle checkmark
            GameObject checkmark = new GameObject("Checkmark");
            checkmark.transform.SetParent(toggleBg.transform, false);
            Image checkImg = checkmark.AddComponent<Image>();
            checkImg.color = Color.green;
            RectTransform checkRect = checkmark.GetComponent<RectTransform>();
            checkRect.anchorMin = new Vector2(0.2f, 0.2f);
            checkRect.anchorMax = new Vector2(0.8f, 0.8f);
            checkRect.offsetMin = Vector2.zero;
            checkRect.offsetMax = Vector2.zero;

            toggle.targetGraphic = toggleBgImg;
            toggle.graphic = checkImg;

            // Toggle label
            GameObject toggleLabel = new GameObject("Label");
            toggleLabel.transform.SetParent(shinyToggle.transform, false);
            TextMeshProUGUI toggleText = toggleLabel.AddComponent<TextMeshProUGUI>();
            toggleText.text = "✨ Shiny Only";
            toggleText.fontSize = 16;
            toggleText.color = Color.black;
            RectTransform labelRect = toggleLabel.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(50, 0);
            labelRect.offsetMax = Vector2.zero;

            // Sort dropdown
            GameObject sortDropdown = new GameObject("SortDropdown");
            sortDropdown.transform.SetParent(filterBar.transform, false);
            TMP_Dropdown dropdown = sortDropdown.AddComponent<TMP_Dropdown>();
            Image dropdownBg = sortDropdown.AddComponent<Image>();
            dropdownBg.color = Color.white;
            RectTransform dropdownRect = sortDropdown.GetComponent<RectTransform>();
            dropdownRect.anchorMin = new Vector2(0.7f, 0.2f);
            dropdownRect.anchorMax = new Vector2(0.95f, 0.8f);
            dropdownRect.offsetMin = Vector2.zero;
            dropdownRect.offsetMax = Vector2.zero;

            // Create ScrollView
            GameObject scrollView = new GameObject("ScrollView");
            scrollView.transform.SetParent(canvas.transform, false);
            ScrollRect scroll = scrollView.AddComponent<ScrollRect>();
            Image scrollBg = scrollView.AddComponent<Image>();
            scrollBg.color = new Color(0.95f, 0.95f, 0.95f, 0.5f);
            RectTransform scrollRect = scrollView.GetComponent<RectTransform>();
            scrollRect.anchorMin = new Vector2(0.02f, 0.02f);
            scrollRect.anchorMax = new Vector2(0.98f, 0.82f);
            scrollRect.offsetMin = Vector2.zero;
            scrollRect.offsetMax = Vector2.zero;

            // Create viewport
            GameObject viewport = new GameObject("Viewport");
            viewport.transform.SetParent(scrollView.transform, false);
            RectTransform viewportRect = viewport.AddComponent<RectTransform>();
            viewportRect.anchorMin = Vector2.zero;
            viewportRect.anchorMax = Vector2.one;
            viewportRect.offsetMin = Vector2.zero;
            viewportRect.offsetMax = Vector2.zero;
            viewport.AddComponent<Mask>();
            viewport.AddComponent<Image>().color = new Color(1, 1, 1, 0.01f);

            // Create content with Grid Layout
            GameObject content = new GameObject("GridContainer");
            content.transform.SetParent(viewport.transform, false);
            RectTransform contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = new Vector2(0, 1);
            contentRect.anchorMax = new Vector2(1, 1);
            contentRect.pivot = new Vector2(0.5f, 1);
            contentRect.anchoredPosition = Vector2.zero;
            
            GridLayoutGroup grid = content.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(200, 250);
            grid.spacing = new Vector2(20, 20);
            grid.padding = new RectOffset(20, 20, 20, 20);
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.constraint = GridLayoutGroup.Constraint.Flexible;
            
            ContentSizeFitter fitter = content.AddComponent<ContentSizeFitter>();
            fitter.horizontalFit = ContentSizeFitter.FitMode.Unconstrained;
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            // Configure ScrollRect
            scroll.content = contentRect;
            scroll.viewport = viewportRect;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.scrollSensitivity = 20;

            // Create Loading Panel
            GameObject loadingPanel = new GameObject("LoadingPanel");
            loadingPanel.transform.SetParent(canvas.transform, false);
            RectTransform loadingRect = loadingPanel.AddComponent<RectTransform>();
            loadingRect.anchorMin = Vector2.zero;
            loadingRect.anchorMax = Vector2.one;
            loadingRect.offsetMin = Vector2.zero;
            loadingRect.offsetMax = Vector2.zero;
            Image loadingBg = loadingPanel.AddComponent<Image>();
            loadingBg.color = new Color(0, 0, 0, 0.8f);
            
            GameObject loadingText = new GameObject("LoadingText");
            loadingText.transform.SetParent(loadingPanel.transform, false);
            TextMeshProUGUI loading = loadingText.AddComponent<TextMeshProUGUI>();
            loading.text = "Loading Collection...";
            loading.fontSize = 24;
            loading.color = Color.white;
            loading.alignment = TextAlignmentOptions.Center;
            RectTransform loadingTextRect = loadingText.GetComponent<RectTransform>();
            loadingTextRect.anchorMin = new Vector2(0.3f, 0.45f);
            loadingTextRect.anchorMax = new Vector2(0.7f, 0.55f);
            loadingTextRect.offsetMin = Vector2.zero;
            loadingTextRect.offsetMax = Vector2.zero;
            
            loadingPanel.SetActive(false);

            // Create Empty State Panel
            GameObject emptyPanel = new GameObject("EmptyStatePanel");
            emptyPanel.transform.SetParent(canvas.transform, false);
            RectTransform emptyRect = emptyPanel.AddComponent<RectTransform>();
            emptyRect.anchorMin = new Vector2(0.3f, 0.3f);
            emptyRect.anchorMax = new Vector2(0.7f, 0.6f);
            emptyRect.offsetMin = Vector2.zero;
            emptyRect.offsetMax = Vector2.zero;
            
            GameObject emptyText = new GameObject("EmptyText");
            emptyText.transform.SetParent(emptyPanel.transform, false);
            TextMeshProUGUI empty = emptyText.AddComponent<TextMeshProUGUI>();
            empty.text = "No animals captured yet!\n\nTap the Camera button in the Main Hub to capture your first animal!";
            empty.fontSize = 20;
            empty.color = new Color(0.5f, 0.5f, 0.5f, 1f);
            empty.alignment = TextAlignmentOptions.Center;
            RectTransform emptyTextRect = emptyText.GetComponent<RectTransform>();
            emptyTextRect.anchorMin = Vector2.zero;
            emptyTextRect.anchorMax = Vector2.one;
            emptyTextRect.offsetMin = Vector2.zero;
            emptyTextRect.offsetMax = Vector2.zero;
            
            emptyPanel.SetActive(false);

            // Save the scene
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/CollectionScene.unity");
            
            Debug.Log("Collection Scene created successfully! Saved to Assets/Scenes/CollectionScene.unity");
        }

        [MenuItem("PokeClone/Quick Setup/Create Main Hub Scene")]
        public static void CreateMainHubScene()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "MainHubScene";
            
            // Create Canvas
            GameObject canvasObj = new GameObject("Canvas");
            Canvas canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvasObj.AddComponent<CanvasScaler>();
            canvasObj.AddComponent<GraphicRaycaster>();

            // Create EventSystem
            GameObject eventSystemObj = new GameObject("EventSystem");
            eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
            eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();

            // Create Title
            GameObject titleObj = new GameObject("Title");
            titleObj.transform.SetParent(canvas.transform, false);
            TextMeshProUGUI titleText = titleObj.AddComponent<TextMeshProUGUI>();
            titleText.text = "Main Hub - You're logged in!";
            titleText.fontSize = 36;
            titleText.alignment = TextAlignmentOptions.Center;
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.2f, 0.7f);
            titleRect.anchorMax = new Vector2(0.8f, 0.9f);
            titleRect.offsetMin = Vector2.zero;
            titleRect.offsetMax = Vector2.zero;

            // Create Camera Button
            CreateButton("CameraButton", canvas.transform,
                new Vector2(0.35f, 0.45f), new Vector2(0.65f, 0.55f), "CAMERA");

            // Create Collection Button
            CreateButton("CollectionButton", canvas.transform,
                new Vector2(0.35f, 0.3f), new Vector2(0.65f, 0.4f), "COLLECTION");

            // Create Logout Button
            GameObject logoutBtn = CreateButton("LogoutButton", canvas.transform,
                new Vector2(0.35f, 0.1f), new Vector2(0.65f, 0.2f), "LOGOUT");

            // Save the scene
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/MainHubScene.unity");
            
            Debug.Log("Main Hub Scene created successfully! Saved to Assets/Scenes/MainHubScene.unity");
        }

        private static GameObject CreateInputField(string name, Transform parent, 
            Vector2 anchorMin, Vector2 anchorMax, string placeholder)
        {
            GameObject inputObj = new GameObject(name);
            inputObj.transform.SetParent(parent, false);
            
            Image inputBg = inputObj.AddComponent<Image>();
            inputBg.color = new Color(0.9f, 0.9f, 0.9f, 1f);
            
            TMP_InputField inputField = inputObj.AddComponent<TMP_InputField>();
            
            RectTransform inputRect = inputObj.GetComponent<RectTransform>();
            inputRect.anchorMin = anchorMin;
            inputRect.anchorMax = anchorMax;
            inputRect.offsetMin = Vector2.zero;
            inputRect.offsetMax = Vector2.zero;

            // Create text area
            GameObject textArea = new GameObject("Text Area");
            textArea.transform.SetParent(inputObj.transform, false);
            RectTransform textAreaRect = textArea.AddComponent<RectTransform>();
            textAreaRect.anchorMin = Vector2.zero;
            textAreaRect.anchorMax = Vector2.one;
            textAreaRect.offsetMin = new Vector2(10, 5);
            textAreaRect.offsetMax = new Vector2(-10, -5);

            // Create placeholder
            GameObject placeholderObj = new GameObject("Placeholder");
            placeholderObj.transform.SetParent(textArea.transform, false);
            TextMeshProUGUI placeholderText = placeholderObj.AddComponent<TextMeshProUGUI>();
            placeholderText.text = placeholder;
            placeholderText.fontSize = 14;
            placeholderText.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
            RectTransform placeholderRect = placeholderObj.GetComponent<RectTransform>();
            placeholderRect.anchorMin = Vector2.zero;
            placeholderRect.anchorMax = Vector2.one;
            placeholderRect.offsetMin = Vector2.zero;
            placeholderRect.offsetMax = Vector2.zero;

            // Create text
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(textArea.transform, false);
            TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
            text.text = "";
            text.fontSize = 14;
            text.color = Color.black;
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            // Configure input field
            inputField.textViewport = textAreaRect;
            inputField.textComponent = text;
            inputField.placeholder = placeholderText;

            return inputObj;
        }

        private static GameObject CreateButton(string name, Transform parent,
            Vector2 anchorMin, Vector2 anchorMax, string text)
        {
            GameObject buttonObj = new GameObject(name);
            buttonObj.transform.SetParent(parent, false);
            
            Image buttonImage = buttonObj.AddComponent<Image>();
            buttonImage.color = new Color(0.3f, 0.7f, 0.3f, 1f);
            
            Button button = buttonObj.AddComponent<Button>();
            
            RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.anchorMin = anchorMin;
            buttonRect.anchorMax = anchorMax;
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;

            // Create button text
            GameObject buttonTextObj = new GameObject("Text");
            buttonTextObj.transform.SetParent(buttonObj.transform, false);
            TextMeshProUGUI buttonText = buttonTextObj.AddComponent<TextMeshProUGUI>();
            buttonText.text = text;
            buttonText.fontSize = 18;
            buttonText.alignment = TextAlignmentOptions.Center;
            buttonText.color = Color.white;
            RectTransform textRect = buttonTextObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return buttonObj;
        }

        private void OnGUI()
        {
            GUILayout.Label("PokeClone Scene Setup Helper", EditorStyles.boldLabel);
            GUILayout.Space(10);
            
            if (GUILayout.Button("Create All Test Scenes", GUILayout.Height(40)))
            {
                CreateSplashScene();
                CreateLoginScene();
                CreateMainHubScene();
                
                EditorUtility.DisplayDialog("Success", 
                    "All test scenes created!\n\n" +
                    "- SplashScene.unity\n" +
                    "- LoginScene.unity\n" +
                    "- MainHubScene.unity\n\n" +
                    "Next: Add scenes to Build Settings", "OK");
            }
            
            GUILayout.Space(20);
            GUILayout.Label("Individual Scene Creation:", EditorStyles.label);
            
            if (GUILayout.Button("Create Splash Scene"))
                CreateSplashScene();
            
            if (GUILayout.Button("Create Login Scene"))
                CreateLoginScene();
                
            if (GUILayout.Button("Create Main Hub Scene"))
                CreateMainHubScene();
            
            GUILayout.Space(20);
            
            if (GUILayout.Button("Add All Scenes to Build Settings", GUILayout.Height(30)))
            {
                AddScenesToBuildSettings();
            }
        }

        private void AddScenesToBuildSettings()
        {
            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>();
            
            string[] scenePaths = {
                "Assets/Scenes/SplashScene.unity",
                "Assets/Scenes/LoginScene.unity",
                "Assets/Scenes/SignupScene.unity",
                "Assets/Scenes/MainHubScene.unity",
                "Assets/Scenes/SampleScene.unity"
            };
            
            foreach (string path in scenePaths)
            {
                if (System.IO.File.Exists(path))
                {
                    scenes.Add(new EditorBuildSettingsScene(path, true));
                }
            }
            
            EditorBuildSettings.scenes = scenes.ToArray();
            
            EditorUtility.DisplayDialog("Success", 
                "Scenes added to Build Settings!\n\n" +
                "You can now test the app.", "OK");
        }
    }
}