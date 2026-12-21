using UnityEngine;
using UnityEngine.UI;

namespace Line98.Presentation
{
    /// <summary>One line of the settings window: on/off button, name, percentage and slider.</summary>
    public sealed class VolumeRow : MonoBehaviour
    {
        // Used when the player switches on a setting whose slider is at zero.
        private const float DefaultVolume = 0.5f;

        private IVolumeSetting _setting;
        private Sprite _onIcon;
        private Sprite _offIcon;
        private Image _icon;
        private Text _percent;
        private Slider _slider;

        public static VolumeRow Create(UiFactory ui, Transform parent, float y, string label,
            Sprite onIcon, Sprite offIcon, IVolumeSetting setting)
        {
            RectTransform root = ui.CreateRect(label, parent, new Vector2(0f, y), new Vector2(540f, 100f));
            var row = root.gameObject.AddComponent<VolumeRow>();
            row._onIcon = onIcon;
            row._offIcon = offIcon;
            row._setting = setting;
            row.Build(ui, label);
            setting.Changed += row.Refresh;
            row.Refresh();
            return row;
        }

        private void OnDestroy()
        {
            if (_setting != null)
                _setting.Changed -= Refresh;
        }

        private void Build(UiFactory ui, string label)
        {
            Button toggle = ui.CreateButton("Toggle", transform, new Vector2(-228f, 0f),
                new Vector2(84f, 88f), ui.Theme.PrimaryColor);
            toggle.onClick.AddListener(OnToggleClicked);
            _icon = ui.CreateImage("Icon", toggle.transform, new Vector2(0f, 5f), new Vector2(46f, 46f),
                _onIcon, Color.white);

            Text name = ui.CreateText("Name", transform, new Vector2(-10f, 26f), new Vector2(300f, 40f),
                label, 28, Color.white);
            name.alignment = TextAnchor.MiddleLeft;

            _percent = ui.CreateText("Percent", transform, new Vector2(195f, 26f), new Vector2(150f, 40f),
                string.Empty, 26, ui.Theme.CaptionColor);
            _percent.alignment = TextAnchor.MiddleRight;

            _slider = ui.CreateSlider("Slider", transform, new Vector2(55f, -22f), new Vector2(430f, 56f));
            _slider.SetValueWithoutNotify(_setting.Volume);
            _slider.onValueChanged.AddListener(OnSliderMoved);
        }

        private void OnToggleClicked()
        {
            bool wasAudible = _setting.Level > 0f;
            if (!wasAudible && _setting.Volume <= 0f)
                _setting.Volume = DefaultVolume;
            _setting.IsOn = !wasAudible;
        }

        private void OnSliderMoved(float value)
        {
            _setting.Volume = value;
            // Moving the slider is a clear wish to hear something.
            _setting.IsOn = value > 0f;
        }

        private void Refresh()
        {
            _icon.sprite = _setting.Level > 0f ? _onIcon : _offIcon;
            _percent.text = _setting.IsOn ? Mathf.RoundToInt(_setting.Volume * 100f) + "%" : "Tắt";
            _slider.SetValueWithoutNotify(_setting.Volume);
        }
    }
}
