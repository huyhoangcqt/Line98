using System.Collections;
using System.Collections.Generic;
using Line98.Core;
using Line98.Presentation;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct BallProperty{
    public Sprite image;
    public BallAttributeScriptableObject ballAttributeSObj;
}

/// <summary>
/// Draws and animates the balls. The rules live in Line98.Core; this class only shows results.
/// A ball's color index is its index in ballProperties.
/// </summary>
public class BallMatrix : MonoBehaviour, IBoardView
{
    [SerializeField] private BallProperty[] ballProperties;
    [SerializeField] private GameObject templateBall, ballCanvas;

    [Header("Animation")]
    [SerializeField, Min(0.01f)] private float secondsPerCell = 0.04f;
    [SerializeField, Min(0.01f)] private float spawnSeconds = 0.15f;
    [SerializeField, Min(0.01f)] private float explodeSeconds = 0.2f;
    [SerializeField, Range(0.1f, 0.9f)] private float previewScale = 0.35f;

    private readonly Dictionary<GridPosition, BallController> _balls =
        new Dictionary<GridPosition, BallController>();
    private readonly List<BallController> _previews = new List<BallController>();
    private readonly List<BallController> _exploding = new List<BallController>();
    private IBoardLayout _layout;

    public int ColorCount => ballProperties.Length;

    public void Initialize(IBoardLayout layout)
    {
        _layout = layout;
    }

    public void Clear()
    {
        DestroyAll(_balls.Values);
        _balls.Clear();
        DestroyAll(_previews);
        _previews.Clear();
        DestroyAll(_exploding);
        _exploding.Clear();
    }

    public void Select(GridPosition position)
    {
        if (_balls.TryGetValue(position, out BallController ball))
            ball.SelectBall();
    }

    public void Deselect(GridPosition position)
    {
        if (_balls.TryGetValue(position, out BallController ball))
            ball.UnselectedBall();
    }

    public void ShowPreview(IReadOnlyList<BallSpawn> balls)
    {
        DestroyAll(_previews);
        _previews.Clear();

        foreach (BallSpawn spawn in balls)
        {
            BallController preview = CreateBall(spawn);
            preview.Scale = previewScale;
            // Behind the real balls, so a ball that passes over covers it.
            preview.transform.SetAsFirstSibling();
            _previews.Add(preview);
        }
    }

    public IEnumerator Move(IReadOnlyList<GridPosition> path)
    {
        GridPosition from = path[0];
        GridPosition to = path[path.Count - 1];

        BallController ball = _balls[from];
        _balls.Remove(from);
        _balls.Add(to, ball);
        ball.transform.SetAsLastSibling();

        for (int i = 1; i < path.Count; i++)
        {
            Vector2 start = _layout.GetCellPosition(path[i - 1]);
            Vector2 end = _layout.GetCellPosition(path[i]);
            for (float time = 0f; time < secondsPerCell; time += Time.deltaTime)
            {
                ball.Position = Vector2.Lerp(start, end, time / secondsPerCell);
                yield return null;
            }
        }
        ball.Position = _layout.GetCellPosition(to);
    }

    public IEnumerator Spawn(IReadOnlyList<BallSpawn> balls)
    {
        DestroyAll(_previews);
        _previews.Clear();

        var spawned = new List<BallController>(balls.Count);
        foreach (BallSpawn spawn in balls)
        {
            BallController ball = CreateBall(spawn);
            _balls.Add(spawn.Position, ball);
            spawned.Add(ball);
        }

        return AnimateScale(spawned, previewScale, 1f, spawnSeconds);
    }

    public IEnumerator Explode(IReadOnlyCollection<GridPosition> positions)
    {
        foreach (GridPosition position in positions)
        {
            if (!_balls.TryGetValue(position, out BallController ball))
                continue;

            _balls.Remove(position);
            _exploding.Add(ball);
        }

        yield return AnimateScale(_exploding, 1.2f, 0f, explodeSeconds);

        DestroyAll(_exploding);
        _exploding.Clear();
    }

    private BallController CreateBall(BallSpawn spawn)
    {
        BallProperty property = ballProperties[spawn.Color];
        GameObject ballObject = Instantiate(templateBall, ballCanvas.transform, false);
        ballObject.SetActive(true);
        ballObject.name = "Ball " + spawn.Position;

        var image = ballObject.GetComponent<Image>();
        image.sprite = property.image;
        image.raycastTarget = false;
        ballObject.GetComponent<BallAttribute>().ballAttribute = property.ballAttributeSObj;

        var ball = ballObject.GetComponent<BallController>();
        ball.Position = _layout.GetCellPosition(spawn.Position);
        return ball;
    }

    private static IEnumerator AnimateScale(List<BallController> balls, float from, float to, float seconds)
    {
        for (float time = 0f; time < seconds; time += Time.deltaTime)
        {
            SetScale(balls, Mathf.Lerp(from, to, time / seconds));
            yield return null;
        }
        SetScale(balls, to);
    }

    private static void SetScale(List<BallController> balls, float scale)
    {
        foreach (BallController ball in balls)
            ball.Scale = scale;
    }

    private static void DestroyAll(IEnumerable<BallController> balls)
    {
        foreach (BallController ball in balls)
        {
            if (ball != null)
                Destroy(ball.gameObject);
        }
    }
}
