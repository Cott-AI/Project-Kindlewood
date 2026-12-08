namespace Buildings.BuildingUI
{
    using System.Collections.Generic;
    using UnityEngine;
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
        [SerializeField] private Transform slotsContainer;
        [SerializeField] private BuildSlotUI slotPrefab;
        [SerializeField] private TextMeshProUGUI selectedInfoText;

        [Header("Colors")]
        [SerializeField] private Color affordableColor = Color.white;
        [SerializeField] private Color unaffordableColor = new Color(1f, 0.35f, 0.35f);

        private readonly List<BuildSlotUI> _spawnedSlots = new List<BuildSlotUI>();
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
            BuildSlots();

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

        private void BuildSlots()
        {
            foreach (var slot in _spawnedSlots)
            {
                if (slot != null) Destroy(slot.gameObject);
            }
            _spawnedSlots.Clear();

            if (!playerBuilder || !slotsContainer || !slotPrefab) return;

            var buildings = playerBuilder.AvailableBuildings;
            foreach (var t in buildings)
            {
                BuildSlotUI newSlot = Instantiate(slotPrefab, slotsContainer);
                newSlot.Setup(t);
                _spawnedSlots.Add(newSlot);
            }
        }

        private void HandleBuildModeChanged(bool isActive)
        {
            if (panelRoot)
            {
                panelRoot.SetActive(isActive);
            }

            if (isActive && playerBuilder && playerBuilder.SelectedBuilding)
            {
                HandleSelectedBuildingChanged(playerBuilder.SelectedBuilding);
            }
        }

        private void HandleSelectedBuildingChanged(BuildingData data)
        {
            _currentData = data;
            if (!_currentData) return;

            var buildings = playerBuilder.AvailableBuildings;
            for (int i = 0; i < _spawnedSlots.Count; i++)
            {
                bool isSelected = i < buildings.Count && buildings[i] == _currentData;
                _spawnedSlots[i].SetSelected(isSelected);
            }

            RefreshCostDisplay();
        }

        private void RefreshCostDisplay()
        {
            if (_currentData == null || selectedInfoText == null) return;

            int owned = resourceBox != null ? resourceBox.GetResourceCount(_currentData.requiredResource) : 0;
            int required = _currentData.resourceCost;

            selectedInfoText.text = $"{_currentData.buildingName} — {_currentData.requiredResource}: {required} ({owned})";
            selectedInfoText.color = owned >= required ? affordableColor : unaffordableColor;
        }
    }
}