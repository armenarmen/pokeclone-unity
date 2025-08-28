using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Networking;
using TMPro;
using PokeClone.Core;
using PokeClone.API.Services;
using PokeClone.API.Models;
using System.Collections;
using System.Collections.Generic;

namespace PokeClone.UI
{
    public class CollectionUI : MonoBehaviour
    {
        [Header("UI References")]
        [SerializeField] private Transform gridContainer;
        [SerializeField] private GameObject animalCardPrefab;
        [SerializeField] private GameObject loadingPanel;
        [SerializeField] private GameObject emptyStatePanel;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text statsText;
        [SerializeField] private Button backButton;
        [SerializeField] private Button refreshButton;
        [SerializeField] private ScrollRect scrollRect;
        
        [Header("Filter Options")]
        [SerializeField] private Toggle shinyOnlyToggle;
        [SerializeField] private TMP_Dropdown sortDropdown;
        
        private List<CapturedAnimal> allAnimals = new List<CapturedAnimal>();
        private List<GameObject> cardInstances = new List<GameObject>();
        private bool isLoading = false;

        private void Start()
        {
            FindUIElements();
            SetupButtons();
            SetupFilters();
            LoadCollection();
        }

        private void FindUIElements()
        {
            if (gridContainer == null)
                gridContainer = GameObject.Find("GridContainer")?.transform;
            if (loadingPanel == null)
                loadingPanel = GameObject.Find("LoadingPanel");
            if (emptyStatePanel == null)
                emptyStatePanel = GameObject.Find("EmptyStatePanel");
            if (titleText == null)
                titleText = GameObject.Find("TitleText")?.GetComponent<TMP_Text>();
            if (statsText == null)
                statsText = GameObject.Find("StatsText")?.GetComponent<TMP_Text>();
            if (backButton == null)
                backButton = GameObject.Find("BackButton")?.GetComponent<Button>();
            if (refreshButton == null)
                refreshButton = GameObject.Find("RefreshButton")?.GetComponent<Button>();
            if (scrollRect == null)
                scrollRect = GameObject.Find("ScrollView")?.GetComponent<ScrollRect>();
            if (shinyOnlyToggle == null)
                shinyOnlyToggle = GameObject.Find("ShinyOnlyToggle")?.GetComponent<Toggle>();
            if (sortDropdown == null)
                sortDropdown = GameObject.Find("SortDropdown")?.GetComponent<TMP_Dropdown>();
        }

        private void SetupButtons()
        {
            if (backButton != null)
                backButton.onClick.AddListener(OnBackClicked);
            
            if (refreshButton != null)
                refreshButton.onClick.AddListener(OnRefreshClicked);
        }

        private void SetupFilters()
        {
            if (shinyOnlyToggle != null)
                shinyOnlyToggle.onValueChanged.AddListener(OnFilterChanged);
            
            if (sortDropdown != null)
            {
                sortDropdown.ClearOptions();
                var options = new List<string> { "Date Captured", "Level", "Name", "Rarity" };
                sortDropdown.AddOptions(options);
                sortDropdown.onValueChanged.AddListener(OnSortChanged);
            }
        }

        private void LoadCollection()
        {
            if (isLoading) return;
            
            isLoading = true;
            SetLoadingState(true);
            
            bool shinyOnly = shinyOnlyToggle != null && shinyOnlyToggle.isOn;
            
            CapturedAnimalService.Instance.GetAllCapturedAnimals((success, animals, total, shinyCount) =>
            {
                isLoading = false;
                SetLoadingState(false);
                
                if (success && animals != null)
                {
                    allAnimals = new List<CapturedAnimal>(animals);
                    UpdateStats(total, shinyCount);
                    DisplayAnimals();
                }
                else
                {
                    ShowError("Failed to load collection");
                }
            }, shinyOnly);
        }

        private void UpdateStats(int total, int shinyCount)
        {
            if (titleText != null)
                titleText.text = $"My Collection ({total})";
            
            if (statsText != null)
                statsText.text = $"Total: {total} | Shiny: {shinyCount}";
        }

        private void DisplayAnimals()
        {
            ClearGrid();
            
            if (allAnimals.Count == 0)
            {
                ShowEmptyState();
                return;
            }
            
            HideEmptyState();
            
            // Sort animals based on dropdown
            SortAnimals();
            
            // Create cards for each animal
            foreach (var animal in allAnimals)
            {
                CreateAnimalCard(animal);
            }
        }

        private void CreateAnimalCard(CapturedAnimal animal)
        {
            GameObject card = null;
            
            // Use prefab if available, otherwise create simple card
            if (animalCardPrefab != null)
            {
                card = Instantiate(animalCardPrefab, gridContainer);
            }
            else
            {
                card = CreateSimpleCard();
            }
            
            // Set up the card data
            SetupCardData(card, animal);
            
            cardInstances.Add(card);
        }

        private GameObject CreateSimpleCard()
        {
            GameObject card = new GameObject("AnimalCard");
            card.transform.SetParent(gridContainer, false);
            
            // Add layout element for grid
            LayoutElement layout = card.AddComponent<LayoutElement>();
            layout.preferredWidth = 200;
            layout.preferredHeight = 250;
            
            // Add background
            Image bg = card.AddComponent<Image>();
            bg.color = new Color(0.95f, 0.95f, 0.95f, 1f);
            
            // Add button for interaction
            Button btn = card.AddComponent<Button>();
            
            // Create content container
            GameObject content = new GameObject("Content");
            content.transform.SetParent(card.transform, false);
            RectTransform contentRect = content.AddComponent<RectTransform>();
            contentRect.anchorMin = Vector2.zero;
            contentRect.anchorMax = Vector2.one;
            contentRect.offsetMin = new Vector2(10, 10);
            contentRect.offsetMax = new Vector2(-10, -10);
            
            // Add vertical layout
            VerticalLayoutGroup vlg = content.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 5;
            vlg.padding = new RectOffset(5, 5, 5, 5);
            vlg.childControlHeight = false;
            vlg.childControlWidth = true;
            vlg.childForceExpandHeight = false;
            vlg.childForceExpandWidth = true;
            
            // Create image placeholder with aspect ratio
            GameObject imageObj = new GameObject("Image");
            imageObj.transform.SetParent(content.transform, false);
            RawImage img = imageObj.AddComponent<RawImage>();
            AspectRatioFitter aspectFitter = imageObj.AddComponent<AspectRatioFitter>();
            aspectFitter.aspectMode = AspectRatioFitter.AspectMode.HeightControlsWidth;
            aspectFitter.aspectRatio = 1.0f;
            LayoutElement imgLayout = imageObj.AddComponent<LayoutElement>();
            imgLayout.preferredHeight = 120;
            
            // Add loading indicator
            GameObject loadingText = new GameObject("LoadingText");
            loadingText.transform.SetParent(imageObj.transform, false);
            TMP_Text loading = loadingText.AddComponent<TextMeshProUGUI>();
            loading.text = "Loading...";
            loading.fontSize = 10;
            loading.color = new Color(1, 1, 1, 0.7f);
            loading.alignment = TextAlignmentOptions.Center;
            RectTransform loadingRect = loading.GetComponent<RectTransform>();
            loadingRect.anchorMin = Vector2.zero;
            loadingRect.anchorMax = Vector2.one;
            loadingRect.offsetMin = Vector2.zero;
            loadingRect.offsetMax = Vector2.zero;
            
            // Create name text
            GameObject nameObj = new GameObject("NameText");
            nameObj.transform.SetParent(content.transform, false);
            TMP_Text nameText = nameObj.AddComponent<TextMeshProUGUI>();
            nameText.text = "Animal Name";
            nameText.fontSize = 16;
            nameText.fontStyle = FontStyles.Bold;
            nameText.alignment = TextAlignmentOptions.Center;
            
            // Create level text
            GameObject levelObj = new GameObject("LevelText");
            levelObj.transform.SetParent(content.transform, false);
            TMP_Text levelText = levelObj.AddComponent<TextMeshProUGUI>();
            levelText.text = "Level 1";
            levelText.fontSize = 14;
            levelText.alignment = TextAlignmentOptions.Center;
            
            // Create rarity text
            GameObject rarityObj = new GameObject("RarityText");
            rarityObj.transform.SetParent(content.transform, false);
            TMP_Text rarityText = rarityObj.AddComponent<TextMeshProUGUI>();
            rarityText.text = "Common";
            rarityText.fontSize = 12;
            rarityText.alignment = TextAlignmentOptions.Center;
            
            // Create HP bar
            GameObject hpBar = new GameObject("HPBar");
            hpBar.transform.SetParent(content.transform, false);
            LayoutElement hpLayout = hpBar.AddComponent<LayoutElement>();
            hpLayout.preferredHeight = 20;
            
            Image hpBg = hpBar.AddComponent<Image>();
            hpBg.color = new Color(0.3f, 0.3f, 0.3f, 1f);
            
            GameObject hpFill = new GameObject("Fill");
            hpFill.transform.SetParent(hpBar.transform, false);
            RectTransform fillRect = hpFill.AddComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = new Vector2(1, 1);
            fillRect.offsetMin = Vector2.zero;
            fillRect.offsetMax = Vector2.zero;
            Image fillImg = hpFill.AddComponent<Image>();
            fillImg.color = Color.green;
            
            return card;
        }

        private void SetupCardData(GameObject card, CapturedAnimal animal)
        {
            // Find components
            TMP_Text nameText = card.transform.Find("Content/NameText")?.GetComponent<TMP_Text>();
            TMP_Text levelText = card.transform.Find("Content/LevelText")?.GetComponent<TMP_Text>();
            TMP_Text rarityText = card.transform.Find("Content/RarityText")?.GetComponent<TMP_Text>();
            RectTransform hpFill = card.transform.Find("Content/HPBar/Fill")?.GetComponent<RectTransform>();
            RawImage photoImage = card.transform.Find("Content/Image")?.GetComponent<RawImage>();
            
            // Set data
            if (nameText != null)
            {
                string displayName = !string.IsNullOrEmpty(animal.nickname) ? animal.nickname : animal.animal.name;
                if (animal.is_shiny)
                    displayName = "✨ " + displayName;
                nameText.text = displayName;
            }
            
            // Add shiny effect to image border if shiny
            if (animal.is_shiny && card != null)
            {
                Image cardBg = card.GetComponent<Image>();
                if (cardBg != null)
                {
                    cardBg.color = new Color(1f, 0.95f, 0.7f, 1f);
                }
            }
            
            if (levelText != null)
                levelText.text = $"Level {animal.level}";
            
            if (rarityText != null)
            {
                rarityText.text = animal.animal.rarity;
                // Color based on rarity
                switch (animal.animal.rarity.ToLower())
                {
                    case "common":
                        rarityText.color = Color.gray;
                        break;
                    case "uncommon":
                        rarityText.color = Color.green;
                        break;
                    case "rare":
                        rarityText.color = Color.blue;
                        break;
                    case "legendary":
                        rarityText.color = new Color(1f, 0.5f, 0f); // Orange
                        break;
                }
            }
            
            // Set HP bar
            if (hpFill != null)
            {
                float hpPercent = (float)animal.hp_current / animal.hp_max;
                hpFill.anchorMax = new Vector2(hpPercent, 1);
                
                // Color based on HP
                Image fillImg = hpFill.GetComponent<Image>();
                if (fillImg != null)
                {
                    if (hpPercent > 0.5f)
                        fillImg.color = Color.green;
                    else if (hpPercent > 0.25f)
                        fillImg.color = Color.yellow;
                    else
                        fillImg.color = Color.red;
                }
            }
            
            // Load photo if available
            if (photoImage != null && animal.capture != null && !string.IsNullOrEmpty(animal.capture.photo_url))
            {
                StartCoroutine(LoadPhoto(animal.capture.photo_url, photoImage));
            }
            else if (photoImage != null)
            {
                // Set placeholder color based on type
                Texture2D placeholder = new Texture2D(1, 1);
                Color typeColor = GetTypeColor(animal.animal.species_type);
                placeholder.SetPixel(0, 0, typeColor);
                placeholder.Apply();
                photoImage.texture = placeholder;
            }
            
            // Add click handler
            Button btn = card.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnAnimalCardClicked(animal));
            }
        }
        
        private IEnumerator LoadPhoto(string photoUrl, RawImage targetImage)
        {
            // Hide loading text once image loads
            TMP_Text loadingText = targetImage.transform.Find("LoadingText")?.GetComponent<TMP_Text>();
            
            using (UnityWebRequest request = UnityWebRequestTexture.GetTexture(photoUrl))
            {
                yield return request.SendWebRequest();
                
                if (request.result == UnityWebRequest.Result.Success)
                {
                    Texture2D texture = ((DownloadHandlerTexture)request.downloadHandler).texture;
                    if (targetImage != null)
                    {
                        targetImage.texture = texture;
                        targetImage.color = Color.white;
                        
                        // Update aspect ratio based on actual image
                        AspectRatioFitter aspectFitter = targetImage.GetComponent<AspectRatioFitter>();
                        if (aspectFitter != null && texture != null)
                        {
                            aspectFitter.aspectRatio = (float)texture.width / texture.height;
                        }
                    }
                    
                    // Hide loading text
                    if (loadingText != null)
                        loadingText.gameObject.SetActive(false);
                }
                else
                {
                    Debug.LogWarning($"Failed to load photo from {photoUrl}: {request.error}");
                    
                    // Show error in loading text
                    if (loadingText != null)
                    {
                        loadingText.text = "Failed";
                        loadingText.color = new Color(1, 0.5f, 0.5f, 0.7f);
                    }
                }
            }
        }
        
        private Color GetTypeColor(string type)
        {
            if (string.IsNullOrEmpty(type))
                return Color.gray;
                
            switch (type.ToLower())
            {
                case "fire": return new Color(0.94f, 0.5f, 0.19f);
                case "water": return new Color(0.39f, 0.56f, 0.94f);
                case "grass": return new Color(0.48f, 0.78f, 0.3f);
                case "electric": return new Color(0.97f, 0.82f, 0.17f);
                case "psychic": return new Color(0.98f, 0.35f, 0.53f);
                case "ice": return new Color(0.59f, 0.85f, 0.84f);
                case "dragon": return new Color(0.44f, 0.21f, 0.99f);
                case "dark": return new Color(0.44f, 0.34f, 0.27f);
                case "fairy": return new Color(0.84f, 0.52f, 0.68f);
                case "normal": return new Color(0.66f, 0.65f, 0.48f);
                case "fighting": return new Color(0.76f, 0.18f, 0.16f);
                case "flying": return new Color(0.66f, 0.56f, 0.95f);
                case "poison": return new Color(0.64f, 0.24f, 0.63f);
                case "ground": return new Color(0.89f, 0.75f, 0.4f);
                case "rock": return new Color(0.72f, 0.63f, 0.21f);
                case "bug": return new Color(0.66f, 0.72f, 0.13f);
                case "ghost": return new Color(0.44f, 0.35f, 0.6f);
                case "steel": return new Color(0.72f, 0.72f, 0.81f);
                default: return Color.gray;
            }
        }

        private void OnAnimalCardClicked(CapturedAnimal animal)
        {
            Debug.Log($"Clicked on {animal.DisplayName} (Level {animal.level})");
            
            // Store selected animal for detail view
            PlayerPrefs.SetInt("SelectedAnimalId", animal.id);
            PlayerPrefs.Save();
            
            // Navigate to detail view (future implementation)
            // SceneNavigator.Instance.LoadAnimalDetail();
            
            // For now, show details in console
            Debug.Log($"=== {animal.DisplayName} ===");
            Debug.Log($"Species: {animal.animal.name}");
            Debug.Log($"Type: {animal.animal.species_type}");
            Debug.Log($"Level: {animal.level} (XP: {animal.experience_points})");
            Debug.Log($"HP: {animal.hp_current}/{animal.hp_max}");
            Debug.Log($"Stats: ATK:{animal.attack} DEF:{animal.defense} SPD:{animal.speed}");
            Debug.Log($"Nature: {animal.nature}");
            if (animal.is_shiny)
                Debug.Log("⭐ SHINY ⭐");
            
            // Show photo info for debugging
            if (animal.capture != null && !string.IsNullOrEmpty(animal.capture.photo_url))
            {
                Debug.Log($"Photo URL: {animal.capture.photo_url}");
                Debug.Log($"Photo Title: {animal.capture.title}");
            }
            else
            {
                Debug.Log("No photo available for this animal");
            }
        }

        private void SortAnimals()
        {
            if (sortDropdown == null) return;
            
            switch (sortDropdown.value)
            {
                case 0: // Date Captured
                    allAnimals.Sort((a, b) => b.id.CompareTo(a.id));
                    break;
                case 1: // Level
                    allAnimals.Sort((a, b) => b.level.CompareTo(a.level));
                    break;
                case 2: // Name
                    allAnimals.Sort((a, b) => string.Compare(a.DisplayName, b.DisplayName));
                    break;
                case 3: // Rarity
                    allAnimals.Sort((a, b) => GetRarityValue(b.animal.rarity).CompareTo(GetRarityValue(a.animal.rarity)));
                    break;
            }
        }

        private int GetRarityValue(string rarity)
        {
            switch (rarity.ToLower())
            {
                case "legendary": return 4;
                case "rare": return 3;
                case "uncommon": return 2;
                case "common": return 1;
                default: return 0;
            }
        }

        private void ClearGrid()
        {
            foreach (var card in cardInstances)
            {
                if (card != null)
                    Destroy(card);
            }
            cardInstances.Clear();
        }

        private void OnFilterChanged(bool shinyOnly)
        {
            LoadCollection();
        }

        private void OnSortChanged(int index)
        {
            DisplayAnimals();
        }

        private void OnBackClicked()
        {
            SceneNavigator.Instance.GoBack();
        }

        private void OnRefreshClicked()
        {
            LoadCollection();
        }

        private void SetLoadingState(bool loading)
        {
            if (loadingPanel != null)
                loadingPanel.SetActive(loading);
            
            if (backButton != null)
                backButton.interactable = !loading;
            
            if (refreshButton != null)
                refreshButton.interactable = !loading;
        }

        private void ShowEmptyState()
        {
            if (emptyStatePanel != null)
                emptyStatePanel.SetActive(true);
        }

        private void HideEmptyState()
        {
            if (emptyStatePanel != null)
                emptyStatePanel.SetActive(false);
        }

        private void ShowError(string message)
        {
            Debug.LogError($"Collection Error: {message}");
            // Could show error UI here
        }

        private void OnDestroy()
        {
            if (backButton != null)
                backButton.onClick.RemoveListener(OnBackClicked);
            
            if (refreshButton != null)
                refreshButton.onClick.RemoveListener(OnRefreshClicked);
            
            if (shinyOnlyToggle != null)
                shinyOnlyToggle.onValueChanged.RemoveListener(OnFilterChanged);
            
            if (sortDropdown != null)
                sortDropdown.onValueChanged.RemoveListener(OnSortChanged);
        }
    }
}