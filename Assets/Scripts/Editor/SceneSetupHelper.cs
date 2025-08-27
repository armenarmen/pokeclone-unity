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