using UnityEngine;

namespace Line98.Presentation
{
    /// <summary>
    /// Pops a floating text in and fades its sprites out. Put it on the root of a floating text
    /// prefab. It restarts whenever the pool activates the object again.
    /// </summary>
    public sealed class FloatingTextPop : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float popSeconds = 0.22f;
        [SerializeField, Min(0f)] private float fadeStart = 0.7f;
        [SerializeField, Min(0.01f)] private float fadeSeconds = 0.25f;

        private SpriteRenderer[] _sprites;
        private float _elapsed;

        private void Awake()
        {
            _sprites = GetComponentsInChildren<SpriteRenderer>(true);
        }

        private void OnEnable()
        {
            _elapsed = 0f;
            Apply();
        }

        private void Update()
        {
            _elapsed += Time.deltaTime;
            Apply();
        }

        private void Apply()
        {
            float scale = Mathf.LerpUnclamped(0.3f, 1f, Easing.OutBack(_elapsed / popSeconds));
            transform.localScale = new Vector3(scale, scale, 1f);

            float alpha = 1f - Mathf.Clamp01((_elapsed - fadeStart) / fadeSeconds);
            foreach (SpriteRenderer sprite in _sprites)
            {
                Color color = sprite.color;
                color.a = alpha;
                sprite.color = color;
            }
        }
    }
}
