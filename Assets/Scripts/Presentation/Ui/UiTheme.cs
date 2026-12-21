using UnityEngine;

namespace Line98.Presentation
{
    /// <summary>Sprites, font and colors of the UI. Edit the asset to restyle the whole game.</summary>
    [CreateAssetMenu(fileName = "UiTheme", menuName = "Line98/UI Theme")]
    public sealed class UiTheme : ScriptableObject
    {
        [Header("Sprites")]
        [SerializeField] private Sprite panel;
        [SerializeField] private Sprite button;
        [SerializeField] private Sprite undoIcon;
        [SerializeField] private Sprite restartIcon;
        [SerializeField] private Sprite soundOnIcon;
        [SerializeField] private Sprite soundOffIcon;
        [SerializeField] private Sprite musicOnIcon;
        [SerializeField] private Sprite musicOffIcon;
        [SerializeField] private Sprite settingsIcon;
        [SerializeField] private Sprite circle;

        [Header("Font")]
        [SerializeField] private Font font;

        [Header("Colors")]
        [SerializeField] private Color cardColor = new Color(0.10f, 0.11f, 0.29f);
        [SerializeField] private Color windowColor = new Color(0.20f, 0.22f, 0.50f);
        [SerializeField] private Color primaryColor = new Color(0.36f, 0.43f, 0.98f);
        [SerializeField] private Color accentColor = new Color(1f, 0.80f, 0.25f);
        [SerializeField] private Color captionColor = new Color(0.67f, 0.71f, 0.96f);
        [SerializeField] private Color darkTextColor = new Color(0.16f, 0.13f, 0.30f);

        public Sprite Panel => panel;
        public Sprite Button => button;
        public Sprite UndoIcon => undoIcon;
        public Sprite RestartIcon => restartIcon;
        public Sprite SoundOnIcon => soundOnIcon;
        public Sprite SoundOffIcon => soundOffIcon;
        public Sprite MusicOnIcon => musicOnIcon;
        public Sprite MusicOffIcon => musicOffIcon;
        public Sprite SettingsIcon => settingsIcon;
        public Sprite Circle => circle;

        public Font Font => font != null ? font : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        public Color CardColor => cardColor;
        public Color WindowColor => windowColor;
        public Color PrimaryColor => primaryColor;
        public Color AccentColor => accentColor;
        public Color CaptionColor => captionColor;
        public Color DarkTextColor => darkTextColor;
    }
}
