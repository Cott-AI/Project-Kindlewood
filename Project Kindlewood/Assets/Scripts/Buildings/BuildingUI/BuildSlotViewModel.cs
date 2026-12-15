namespace Buildings.BuildingUI
{
    using System;
    using System.Runtime.CompilerServices;
    using Unity.Properties;
    using UnityEngine;
    using UnityEngine.UIElements;
    using Buildings;

    public class BuildSlotViewModel : INotifyBindablePropertyChanged
    {
        public event EventHandler<BindablePropertyChangedEventArgs> propertyChanged;

        public BuildingData Data { get; }

        private string _infoText;
        private Sprite _icon;
        private Color _textColor = Color.white;
        private Color _borderColor = new Color32(32, 22, 34, 255);

        [CreateProperty]
        public string InfoText
        {
            get => _infoText;
            private set { if (_infoText == value) return; _infoText = value; Notify(); }
        }

        [CreateProperty]
        public Sprite Icon
        {
            get => _icon;
            private set { if (_icon == value) return; _icon = value; Notify(); }
        }

        [CreateProperty]
        public Color TextColor
        {
            get => _textColor;
            private set { if (_textColor == value) return; _textColor = value; Notify(); }
        }

        [CreateProperty]
        public Color BorderColor
        {
            get => _borderColor;
            private set { if (_borderColor == value) return; _borderColor = value; Notify(); }
        }

        private void Notify([CallerMemberName] string property = "")
        {
            propertyChanged?.Invoke(this, new BindablePropertyChangedEventArgs(property));
        }

        public BuildSlotViewModel(BuildingData data)
        {
            Data = data;
            Icon = data != null ? data.previewSprite : null;
            UpdateResources(0);
            SetSelected(false);
        }

        public void UpdateResources(int ownedAmount)
        {
            if (Data == null) return;
            int required = Data.resourceCost;
            InfoText = $"{Data.buildingName}\n{required} ({ownedAmount})";
            TextColor = ownedAmount >= required ? Color.white : new Color(1f, 0.35f, 0.35f);
        }

        public void SetSelected(bool isSelected)
        {
            BorderColor = isSelected
                ? new Color32(255, 220, 90, 255)
                : new Color32(32, 22, 34, 255);
        }
    }
}