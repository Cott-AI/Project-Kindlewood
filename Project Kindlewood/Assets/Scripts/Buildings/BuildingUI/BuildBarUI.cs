namespace Buildings.BuildingUI
{
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using Unity.Properties;
    using UnityEngine;
    using UnityEngine.UIElements;
    using Units;
    using Buildings;
    using Economy;

    [RequireComponent(typeof(PanelRenderer))]
    public class BuildBarUI : MonoBehaviour, INotifyBindablePropertyChanged
    {
        [Header("References")]
        [SerializeField] private PlayerBuilder playerBuilder;
        [SerializeField] private ResourceBox resourceBox;
        [SerializeField] private VisualTreeAsset buildSlotTemplate;

        public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

        private DisplayStyle _barVisibility = DisplayStyle.None;
        private PanelRenderer _panelRenderer;
        private VisualElement _buildBarRoot;
        [CreateProperty]
        public DisplayStyle BarVisibility
        {
            get => _barVisibility;
            private set
            {
                if (_barVisibility == value) return;
                _barVisibility = value;
                Notify();
            }
        }

        [CreateProperty]
        public List<BuildSlotViewModel> Slots { get; } = new List<BuildSlotViewModel>();

        private void Notify([CallerMemberName] string property = "")
        {
            propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(property));
        }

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
                resourceBox.OnResourcesChanged += RefreshAllSlotsCost;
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
                resourceBox.OnResourcesChanged -= RefreshAllSlotsCost;
            }
            if (_panelRenderer != null)
            {
                _panelRenderer.UnregisterUIReloadCallback(OnUIReload);
            }
        }

        private void Start()
        {
            BuildSlots();
            BindUI();

            if (playerBuilder)
            {
                HandleBuildModeChanged(
                    playerBuilder.IsBuildModeActive
                );

                if (playerBuilder.SelectedBuilding)
                {
                    HandleSelectedBuildingChanged(
                        playerBuilder.SelectedBuilding
                    );
                }
            }
            else
            {
                BarVisibility = DisplayStyle.None;
            }
        }

        private void BuildSlots()
        {
            Slots.Clear();

            if (!playerBuilder)
            {
                Debug.LogError("PlayerBuilder puuttuu!");
                return;
            }

            foreach (var building in playerBuilder.AvailableBuildings)
            {
                Slots.Add(new BuildSlotViewModel(building));
            }

            RefreshAllSlotsCost();

            Notify(nameof(Slots));

            Debug.Log("Rakennuksia yhteensä: " + Slots.Count);
        }

        private void HandleBuildModeChanged(bool isActive)
        {
            BarVisibility = isActive
                ? DisplayStyle.Flex
                : DisplayStyle.None;

            Debug.Log($"Build Mode: {isActive}");
            Debug.Log($"BarVisibility: {BarVisibility}");

            if (isActive)
            {
                RefreshAllSlotsCost();

                if (playerBuilder && playerBuilder.SelectedBuilding)
                {
                    HandleSelectedBuildingChanged(
                        playerBuilder.SelectedBuilding
                    );
                }
            }
        }


        private void HandleSelectedBuildingChanged(BuildingData data)
        {
            foreach (var slot in Slots)
            {
                slot.SetSelected(data != null && slot.Data == data);
            }
        }

        private void RefreshAllSlotsCost()
        {
            foreach (var slot in Slots)
            {
                int owned = (resourceBox != null && slot.Data != null)
                    ? resourceBox.GetResourceCount(slot.Data.requiredResource)
                    : 0;
                slot.UpdateResources(owned);
            }
        }
        
        private void BindUI()
        {
            _panelRenderer = GetComponent<PanelRenderer>();

            if (_panelRenderer == null)
            {
                Debug.LogError("PanelRenderer puuttuu!");
                return;
            }

            Debug.Log("PanelRenderer löytyi!");

            _panelRenderer.RegisterUIReloadCallback(OnUIReload);

            Debug.Log("UI Reload Callback rekisteröity!");
        }

        private void OnUIReload(
            PanelRenderer renderer,
            VisualElement root,
            int version)
        {
            var buildBarRoot =
                root.Q<VisualElement>("BuildBarRoot");

            if (buildBarRoot == null)
            {
                Debug.LogError("BuildBarRoot ei löytynyt!");
                return;
            }

            _buildBarRoot = buildBarRoot;

            buildBarRoot.dataSource = this;

            PopulateSlots(root);

            Debug.Log("BuildBarUI yhdistetty!");
        }
        
        private void PopulateSlots(VisualElement root)
        {
            var slotsList = root.Q<ScrollView>("SlotsList");

            if (slotsList == null)
            {
                Debug.LogError("SlotsList ei löytynyt!");
                return;
            }

            if (buildSlotTemplate == null)
            {
                Debug.LogError("BuildSlot Template puuttuu!");
                return;
            }

            slotsList.Clear();

            foreach (var slot in Slots)
            {
                var slotElement = buildSlotTemplate.Instantiate();

                slotElement.dataSource = slot;

                var slotRoot = slotElement.Q<VisualElement>("SlotRoot");

                if (slotRoot != null)
                {
                    BuildingData building = slot.Data;

                    slotRoot.RegisterCallback<ClickEvent>(evt =>
                    {
                        SelectBuilding(building);
                        evt.StopPropagation();
                    });
                }
                else
                {
                    Debug.LogWarning("SlotRoot-elementtiä ei löytynyt!");
                }

                slotsList.Add(slotElement);
            }

            Debug.Log("Rakennusruutuja luotu: " + Slots.Count);
        }
        
        private void SelectBuilding(BuildingData building)
        {
            if (playerBuilder == null)
            {
                Debug.LogError("PlayerBuilder puuttuu!");
                return;
            }

            if (building == null)
                return;

            Debug.Log("Valittu rakennus: " + building.buildingName);

            // Rakennuksen valinta PlayerBuilderissa
            playerBuilder.SelectBuilding(building);
        }
        
        public bool IsPointerOverBuildBar(Vector2 screenPosition)
        {
            if (_buildBarRoot == null ||
                _buildBarRoot.panel == null ||
                BarVisibility == DisplayStyle.None)
            {
                return false;
            }

            Vector2 panelPosition =
                RuntimePanelUtils.ScreenToPanel(
                    _buildBarRoot.panel,
                    screenPosition
                );

            return _buildBarRoot.worldBound.Contains(panelPosition);
        }
    }
}