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

        public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

        private DisplayStyle _barVisibility = DisplayStyle.None;
        private PanelRenderer _panelRenderer;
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
            BindUI();

            BuildSlots();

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
            if (!playerBuilder) return;

            foreach (var building in playerBuilder.AvailableBuildings)
            {
                Slots.Add(new BuildSlotViewModel(building));
            }

            RefreshAllSlotsCost();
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

            _panelRenderer.RegisterUIReloadCallback(OnUIReload);
        }

        private void OnUIReload(
            PanelRenderer renderer,
            VisualElement root,
            int version)
        {
            var buildBarRoot = root.Q<VisualElement>("BuildBarRoot");

            if (buildBarRoot == null)
            {
                Debug.LogError("BuildBarRoot ei löytynyt!");
                return;
            }

            buildBarRoot.dataSource = this;


            Debug.Log("BuildBarUI DataSource yhdistetty!");
            Debug.Log("BarVisibility: " + BarVisibility);
            Debug.Log("Slots count: " + Slots.Count);
            Debug.Log("Root display: " + buildBarRoot.resolvedStyle.display);
        }
    }
}