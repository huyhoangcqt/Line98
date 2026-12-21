using UnityEngine;

/// <summary>Visual state of one ball.</summary>
public class BallController : MonoBehaviour
{
    private static readonly int IsSelected = Animator.StringToHash("isSelected");

    private Animator anim;
    private RectTransform rect;

    /// <summary>Position in canvas units, measured from the canvas center.</summary>
    public Vector2 Position{
        set { rect.anchoredPosition = value; }
    }

    public float Scale{
        set { rect.localScale = new Vector3(value, value, 1f); }
    }

    private void Awake(){
        anim = GetComponent<Animator>();
        rect = (RectTransform)transform;
        StopAnimator();
    }

    public void SelectBall(){
        anim.enabled = true;
        anim.SetBool(IsSelected, true);
    }

    public void UnselectedBall(){
        anim.SetBool(IsSelected, false);
        StopAnimator();
        Scale = 1f;
    }

    // The clips write the ball's scale every frame, which would fight the spawn and explode
    // animations. The Animator therefore runs only while the ball is selected.
    private void StopAnimator(){
        anim.enabled = false;
        foreach (Transform glow in transform)
            glow.gameObject.SetActive(false);
    }
}
