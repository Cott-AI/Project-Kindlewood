namespace Buildings.BuildingUI
{
    using UnityEngine;
    using UnityEngine.UI;
    using Buildings;

    public class BuildSlotUI : MonoBehaviour
    {
        [SerializeField] private Image iconImage;
        [SerializeField] private GameObject highlightFrame;

        public void Setup(BuildingData data)
        {
            if (iconImage != null && data != null)
            {
                iconImage.sprite = data.previewSprite;
                iconImage.enabled = data.previewSprite != null;
                iconImage.preserveAspect = true;
            }

            SetSelected(false);
        }

        public void SetSelected(bool isSelected)
        {
            if (highlightFrame != null)
            {
                highlightFrame.SetActive(isSelected);
            }
        }
    }
}