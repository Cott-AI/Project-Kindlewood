namespace Buildings.BuildingUI
{
    using UnityEngine;
    using UnityEngine.UI;
    using TMPro;
    using Units;
    using Buildings;
    using Economy;
    
    public class BuildBarUI : MonoBehaviour
    {
        [Header("References")] 
        [SerializeField] private PlayerBuilder playerBuilder;
        [SerializeField] private ResourceBox resourceBox;

        [Header("UI Elements")] 
        [SerializeField] private GameObject panelRoot;
        [SerializeField] private Image buildingIcon;
        [SerializeField] private TextMeshProUGUI buildingNameText;
        [SerializeField] private TextMeshProUGUI costText;

        [Header("Colors")] 
        [SerializeField] private Color affordableColor = Color.white;
        [SerializeField] private Color unaffordableColor = new Color(1f, 0.35f, 0.35f);

        private BuildingData _currentData;

        private void Awake()
        {
            if (!playerBuilder) playerBuilder = FindAnyObjectByType<PlayerBuilder>();
            if (!resourceBox) resourceBox = FindAnyObjectByType<ResourceBox>();
        }

        private void OnEnable()
        {
            if (playerBuilder)
            {
                playerBuilder.OnBuildModeChanged += HandleBuildModeChanged;
                playerBuilder.OnSelectedBuildingChanged += HandleSelectedBuildingChanged;
            }

            if (resourceBox)
            {
                resourceBox.OnResourcesChanged += RefreshCostDisplay;
            }
        }

        private void OnDisable()
        {
            if (playerBuilder)
            {
                playerBuilder.OnBuildModeChanged -= HandleBuildModeChanged;
                playerBuilder.OnSelectedBuildingChanged -= HandleSelectedBuildingChanged;
            }

            if (resourceBox)
            {
                resourceBox.OnResourcesChanged -= RefreshCostDisplay;
            }
        }

        private void Start()
        {
            if (playerBuilder)
            {
                HandleBuildModeChanged(playerBuilder.IsBuildModeActive);
                if (playerBuilder.SelectedBuilding)
                {
                    HandleSelectedBuildingChanged(playerBuilder.SelectedBuilding);
                }
            }
            else if (panelRoot)
            {
                panelRoot.SetActive(false);
            }
        }

        private void HandleBuildModeChanged(bool isActive)
        {
            if (panelRoot)
            {
                panelRoot.SetActive(isActive);
            }

            if (isActive)
            {
                RefreshCostDisplay();
            }
        }

        private void HandleSelectedBuildingChanged(BuildingData data)
        {
            _currentData = data;
            if (!_currentData) return;

            if (buildingNameText)
            {
                buildingNameText.text = _currentData.buildingName;
            }

            if (!buildingIcon) return;
            
            buildingIcon.sprite = _currentData.previewSprite;
            buildingIcon.enabled = _currentData.previewSprite;

            RefreshCostDisplay();
        }

        private void RefreshCostDisplay()
        {
            if (_currentData == null || costText == null) return;

            int owned = resourceBox != null ? resourceBox.GetResourceCount(_currentData.requiredResource) : 0;
            int required = _currentData.resourceCost;

            costText.text = $"{_currentData.requiredResource}: {required} ({owned})";
            costText.color = owned >= required ? affordableColor : unaffordableColor;
        }
    }
}