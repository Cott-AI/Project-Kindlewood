namespace Units
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;
    using Economy;
    using System;
    using Buildings;

    [RequireComponent(typeof(PlayerController))]
    public class PlayerBuilder : MonoBehaviour
    {
        [Header("Buildings")]
        [SerializeField] private List<BuildingData> availableBuildings = new List<BuildingData>();
        [SerializeField] private int selectedBuildingIndex;
        
        public event Action<bool> OnBuildModeChanged;
        public event Action<BuildingData> OnSelectedBuildingChanged;
        
        public bool IsBuildModeActive => _isBuildModeActive;
        public BuildingData SelectedBuilding => CurrentBuilding;
        public IReadOnlyList<BuildingData> AvailableBuildings => availableBuildings;

        [Header("Placement Settings")]
        [SerializeField] private float buildOffsetDistance = 1.0f;
        [SerializeField] private float gridSize = 1.0f;
        [Tooltip("Layers that CANNOT be built on (e.g., trees, walls, resource box)")]
        [SerializeField] private LayerMask obstacleLayer = ~0;
        [SerializeField] private Transform buildingsParent;

        [Header("Preview Settings")]
        [SerializeField] private Color validColor = new Color(0f, 1f, 0f, 0.5f);
        [SerializeField] private Color invalidColor = new Color(1f, 0f, 0f, 0.5f);

        [Header("Storage Reference")]
        [SerializeField] private ResourceBox resourceBox;

        private PlayerController _playerController;
        private readonly Collider2D[] _overlapBuffer = new Collider2D[5];
        private ContactFilter2D _obstacleFilter;

        private bool _isBuildModeActive;
        private GameObject _previewObject;
        private SpriteRenderer _previewRenderer;

        private BuildingData CurrentBuilding =>
            availableBuildings is { Count: > 0 }
            ? availableBuildings[Mathf.Clamp(selectedBuildingIndex, 0, availableBuildings.Count - 1)]
            : null;

        private void Awake()
        {
            _playerController = GetComponent<PlayerController>();

            if (!resourceBox)
            {
                resourceBox = FindAnyObjectByType<ResourceBox>();
            }
            
            _obstacleFilter = new ContactFilter2D
            {
                useLayerMask = true,
                layerMask = obstacleLayer,
                useTriggers = false
            };

            CreatePreviewObject();
        }

        private void CreatePreviewObject()
        {
            _previewObject = new GameObject("BuildingPreview");
            _previewRenderer = _previewObject.AddComponent<SpriteRenderer>();
            _previewRenderer.sortingOrder = 100;
            _previewObject.SetActive(false);
        }

        private void Update()
        {
            if (Keyboard.current == null)
                return;

            // Rakennustila päälle / pois B-näppäimellä
            if (Keyboard.current.bKey.wasPressedThisFrame)
            {
                ToggleBuildMode();
            }

            // Ei rakenneta, jos rakennustila ei ole aktiivinen
            if (!_isBuildModeActive || CurrentBuilding == null)
                return;

            // Rakennuksen vaihtaminen hiiren rullalla
            HandleBuildingSelection();

            // Rakennuksen sijainti
            Vector2 buildPos = GetBuildPosition();

            // Päivitetään rakennuksen esikatselu
            _previewObject.transform.position = buildPos;

            // Tarkistetaan, voiko rakennuksen rakentaa
            bool canBuild =
                CanPlaceAt(buildPos, CurrentBuilding) &&
                HasEnoughResources(CurrentBuilding);

            // Vihreä = voi rakentaa, punainen = ei voi
            _previewRenderer.color =
                canBuild ? validColor : invalidColor;

            // Rakentaminen VAIN välilyönnillä
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                TryBuildCurrent(buildPos);
            }
        }

        private void ToggleBuildMode()
        {
            _isBuildModeActive = !_isBuildModeActive;

            if (_isBuildModeActive && CurrentBuilding != null)
            {
                UpdatePreviewSprite();
                _previewObject.SetActive(true);
                OnSelectedBuildingChanged?.Invoke(CurrentBuilding);
            }
            else
            {
                _previewObject.SetActive(false);
            }
            
            OnBuildModeChanged?.Invoke(_isBuildModeActive);
        }
        
        public void SelectBuilding(BuildingData building)
        {
            if (building == null)
                return;

            int index = availableBuildings.IndexOf(building);

            if (index < 0)
            {
                Debug.LogWarning(
                    "[PlayerBuilder] Rakennusta ei löydy!"
                );
                return;
            }

            if (selectedBuildingIndex == index)
                return;

            selectedBuildingIndex = index;

            UpdatePreviewSprite();

            OnSelectedBuildingChanged?.Invoke(CurrentBuilding);

            Debug.Log(
                "[PlayerBuilder] Valittu rakennus: " +
                building.buildingName
            );
        }
        
        private void HandleBuildingSelection()
        {
            if (availableBuildings.Count <= 1) return;

            float scroll = Mouse.current != null ? Mouse.current.scroll.y.ReadValue() : 0f;
            if (scroll > 0f)
            {
                selectedBuildingIndex = (selectedBuildingIndex + 1) % availableBuildings.Count;
                UpdatePreviewSprite();
                OnSelectedBuildingChanged?.Invoke(CurrentBuilding);
            }
            else if (scroll < 0f)
            {
                selectedBuildingIndex = (selectedBuildingIndex - 1 + availableBuildings.Count) % availableBuildings.Count;
                UpdatePreviewSprite();
                OnSelectedBuildingChanged?.Invoke(CurrentBuilding);
            }
        }

        private void UpdatePreviewSprite()
        {
            if (_previewRenderer != null && CurrentBuilding != null)
            {
                _previewRenderer.sprite = CurrentBuilding.previewSprite;
            }
        }

        private Vector2 GetBuildPosition()
        {
            Vector2 facingDir = _playerController != null ? _playerController.LastMoveDirection : Vector2.down;
            if (facingDir == Vector2.zero) facingDir = Vector2.down;

            Vector2 rawPos = (Vector2)transform.position + (facingDir.normalized * buildOffsetDistance);

            if (CurrentBuilding != null && CurrentBuilding.snapToGrid && gridSize > 0f)
            {
                rawPos.x = Mathf.Round(rawPos.x / gridSize) * gridSize;
                rawPos.y = Mathf.Round(rawPos.y / gridSize) * gridSize;
            }

            return rawPos;
        }

        private bool CanPlaceAt(Vector2 position, BuildingData building)
        {
            int hitCount = Physics2D.OverlapCircle(position, building.checkRadius, _obstacleFilter, _overlapBuffer);
            for (int i = 0; i < hitCount; i++)
            {
                if (_overlapBuffer[i] != null && _overlapBuffer[i].gameObject != gameObject)
                {
                    return false;
                }
            }
            return true;
        }

        private bool HasEnoughResources(BuildingData building)
        {
            return resourceBox != null && resourceBox.HasResources(building.requiredResource, building.resourceCost);
        }

        private void TryBuildCurrent(Vector2 buildPos)
        {
            BuildingData buildingData = CurrentBuilding;
            if (!buildingData || !buildingData.prefab || !resourceBox) return;

            if (!CanPlaceAt(buildPos, buildingData))
            {
                Debug.Log("[PlayerBuilder] Rakennuspaikka on tukittu!");
                return;
            }

            if (!resourceBox.TrySpendResources(buildingData.requiredResource, buildingData.resourceCost))
            {
                Debug.Log($"[PlayerBuilder] Ei tarpeeksi resursseja ({buildingData.requiredResource})! Tarvitaan {buildingData.resourceCost}.");
                return;
            }

            GameObject instance = Instantiate(buildingData.prefab, buildPos, Quaternion.identity, buildingsParent);
            
            if (instance.TryGetComponent(out Building buildingComponent))
            {
                buildingComponent.Initialize(buildingData);
            }

            Debug.Log($"[PlayerBuilder] {buildingData.buildingName} rakennettu!");
        }

        private void OnDrawGizmosSelected()
        {
            if (CurrentBuilding == null) return;
            Vector2 buildPos = GetBuildPosition();
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(buildPos, CurrentBuilding.checkRadius);
        }
    }
}