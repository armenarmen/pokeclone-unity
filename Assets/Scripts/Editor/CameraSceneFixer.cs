using UnityEngine;
using UnityEditor;
using UnityEngine.UI;
using TMPro;
using UnityEditor.SceneManagement;

namespace PokeClone.Editor
{
    public class CameraSceneFixer : EditorWindow
    {
        [MenuItem("PokeClone/Fix/Fix Camera Capture Scene")]
        public static void FixCameraCaptureScene()
        {
            // Find or create the PreviewPanel
            GameObject previewPanel = GameObject.Find("PreviewPanel");
            if (previewPanel == null)
            {
                // Find the Canvas first
                GameObject canvas = GameObject.Find("Canvas");
                if (canvas == null)
                {
                    Debug.LogError("Canvas not found! Make sure you're in the CameraCaptureScene.");
                    return;
                }
                
                // Create PreviewPanel
                previewPanel = new GameObject("PreviewPanel");
                previewPanel.transform.SetParent(canvas.transform, false);
                RectTransform previewRect = previewPanel.AddComponent<RectTransform>();
                previewRect.anchorMin = Vector2.zero;
                previewRect.anchorMax = Vector2.one;
                previewRect.offsetMin = Vector2.zero;
                previewRect.offsetMax = Vector2.zero;
                Image previewBg = previewPanel.AddComponent<Image>();
                previewBg.color = new Color(0.95f, 0.95f, 0.95f, 1f);
                
                Debug.Log("Created PreviewPanel");
            }

            // Create or find PreviewImage
            GameObject previewImage = previewPanel.transform.Find("PreviewImage")?.gameObject;
            if (previewImage == null)
            {
                previewImage = new GameObject("PreviewImage");
                previewImage.transform.SetParent(previewPanel.transform, false);
                RawImage previewRaw = previewImage.AddComponent<RawImage>();
                RectTransform previewImageRect = previewImage.GetComponent<RectTransform>();
                previewImageRect.anchorMin = new Vector2(0.1f, 0.35f);
                previewImageRect.anchorMax = new Vector2(0.9f, 0.75f);
                previewImageRect.offsetMin = Vector2.zero;
                previewImageRect.offsetMax = Vector2.zero;
                Debug.Log("Created PreviewImage");
            }

            // Create Title Input
            GameObject titleInput = previewPanel.transform.Find("TitleInput")?.gameObject;
            if (titleInput == null)
            {
                titleInput = CreateInputField("TitleInput", previewPanel.transform,
                    new Vector2(0.1f, 0.25f), new Vector2(0.9f, 0.3f), "Title...");
            }

            // Create Description Input
            GameObject descInput = previewPanel.transform.Find("DescriptionInput")?.gameObject;
            if (descInput == null)
            {
                descInput = CreateInputField("DescriptionInput", previewPanel.transform,
                    new Vector2(0.1f, 0.15f), new Vector2(0.9f, 0.2f), "Description...");
            }

            // Create Upload Button
            GameObject uploadBtn = previewPanel.transform.Find("UploadButton")?.gameObject;
            if (uploadBtn == null)
            {
                uploadBtn = CreateButton("UploadButton", previewPanel.transform,
                    new Vector2(0.55f, 0.05f), new Vector2(0.9f, 0.1f), "UPLOAD");
            }

            // Create Retake Button
            GameObject retakeBtn = previewPanel.transform.Find("RetakeButton")?.gameObject;
            if (retakeBtn == null)
            {
                retakeBtn = CreateButton("RetakeButton", previewPanel.transform,
                    new Vector2(0.1f, 0.05f), new Vector2(0.45f, 0.1f), "RETAKE");
            }

            // Set PreviewPanel inactive by default
            previewPanel.SetActive(false);

            // Save the scene
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            
            Debug.Log("Camera Capture Scene fixed! PreviewPanel and its children have been created.");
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
            
            Button button = buttonObj.AddComponent<Button>();
            Image buttonBg = buttonObj.AddComponent<Image>();
            buttonBg.color = new Color(0.3f, 0.6f, 0.9f, 1f);
            
            RectTransform buttonRect = buttonObj.GetComponent<RectTransform>();
            buttonRect.anchorMin = anchorMin;
            buttonRect.anchorMax = anchorMax;
            buttonRect.offsetMin = Vector2.zero;
            buttonRect.offsetMax = Vector2.zero;

            // Create text
            GameObject textObj = new GameObject("Text");
            textObj.transform.SetParent(buttonObj.transform, false);
            TextMeshProUGUI buttonText = textObj.AddComponent<TextMeshProUGUI>();
            buttonText.text = text;
            buttonText.fontSize = 18;
            buttonText.color = Color.white;
            buttonText.alignment = TextAlignmentOptions.Center;
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero;
            textRect.offsetMax = Vector2.zero;

            return buttonObj;
        }
    }
}