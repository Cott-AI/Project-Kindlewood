namespace Buildings
{
    using UnityEngine;

    public class Building : MonoBehaviour
    {
        [SerializeField] private BuildingData data;

        public BuildingData Data => data;

        public void Initialize(BuildingData buildingData)
        {
            data = buildingData;
        }
    }
}