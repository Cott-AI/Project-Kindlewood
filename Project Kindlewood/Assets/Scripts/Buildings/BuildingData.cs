namespace Buildings
{
    using UnityEngine;

    [CreateAssetMenu(fileName = "NewBuilding", menuName = "Buildings/Building Data")]
    public class BuildingData : ScriptableObject
    {
        [Header("Basic Info")]
        public string buildingName = "Campfire";
        public GameObject prefab;
        public Sprite previewSprite;

        [Header("Cost")]
        public string requiredResource = "Wood";
        public int resourceCost = 5;

        [Header("Placement")]
        public float checkRadius = 0.4f;
        public bool snapToGrid;
    }
}