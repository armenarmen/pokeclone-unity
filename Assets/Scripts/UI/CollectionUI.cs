using UnityEngine;
using UnityEngine.UI;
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
            
            // Create image placeholder
            GameObject imageObj = new GameObject("Image");
            imageObj.transform.SetParent(content.transform, false);
            RawImage img = imageObj.AddComponent<RawImage>();
            LayoutElement imgLayout = imageObj.AddComponent<LayoutElement>();
            imgLayout.preferredHeight = 120;
            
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
            
            // Set data
            if (nameText != null)
            {
                string displayName = !string.IsNullOrEmpty(animal.nickname) ? animal.nickname : animal.animal.name;
                if (animal.is_shiny)
                    displayName = "✨ " + displayName;
                nameText.text = displayName;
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
            
            // Add click handler
            Button btn = card.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() => OnAnimalCardClicked(animal));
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