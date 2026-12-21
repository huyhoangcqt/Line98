using System;
using Line98.Core;
using UnityEngine;
using YellowCat.Services;

namespace Line98.Presentation
{
    /// <summary>
    /// Shows "+points" where a line was cleared, and a word for clears made in a row.
    /// Adapter between the game and the FloatingText package.
    /// </summary>
    public sealed class FloatingTextFeedback : ClearFeedback
    {
        [Serializable]
        private struct ComboLevel
        {
            [Min(1)] public int combo;
            public EnumFTType type;
        }

        // World size of one canvas unit at 1080 x 1920, the size the prefabs were made for.
        private const float ReferenceScale = 18f / 1280f;

        [Tooltip("UICanvas: positions below are in its units, measured from the center.")]
        [SerializeField] private RectTransform canvas;
        [SerializeField] private EnumFTType pointsType = EnumFTType.Points;

        [Tooltip("The highest level that the combo reaches is shown.")]
        [SerializeField] private ComboLevel[] comboLevels = new ComboLevel[0];

        [Header("Placement")]
        [SerializeField] private float maxPointsX = 270f;
        [SerializeField] private float comboOffsetY = 115f;
        [SerializeField] private float maxComboY = 190f;

        public override void Show(LineClear clear, Vector3 worldPosition)
        {
            FloatingTextMgr manager = FloatingTextMgr.Instance;
            FitToScreen(manager);

            Vector3 points = canvas.InverseTransformPoint(worldPosition);
            points.x = Mathf.Clamp(points.x, -maxPointsX, maxPointsX);
            manager.ShowHealText(pointsType, canvas.TransformPoint(points), clear.Points);

            if (!TryGetComboType(clear.Combo, out EnumFTType comboType))
                return;

            // The words are wide, so they stay in the middle of the screen. They go above the
            // points, or below them when that would cover the score.
            float comboY = points.y + comboOffsetY;
            if (comboY > maxComboY)
                comboY = points.y - comboOffsetY;
            manager.ShowEffectText(comboType, canvas.TransformPoint(new Vector3(0f, comboY, points.z)));
        }

        private bool TryGetComboType(int combo, out EnumFTType type)
        {
            type = default;
            int best = 0;
            foreach (ComboLevel level in comboLevels)
            {
                if (level.combo <= combo && level.combo > best)
                {
                    best = level.combo;
                    type = level.type;
                }
            }
            return best > 0;
        }

        /// <summary>Keeps the texts in proportion to the board on narrow and wide screens.</summary>
        private void FitToScreen(FloatingTextMgr manager)
        {
            Canvas textCanvas = manager.GetComponentInChildren<Canvas>();
            if (textCanvas == null)
                return;

            float scale = canvas.lossyScale.x / ReferenceScale;
            textCanvas.transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
