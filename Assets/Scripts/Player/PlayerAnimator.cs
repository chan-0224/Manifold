using UnityEngine;

public class PlayerAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] downFrames;
    [SerializeField] private Sprite[] upFrames;
    [SerializeField] private Sprite[] sideFrames;
    [SerializeField] private float frameTime = 0.15f;

    private SpriteRenderer sr;
    private Rigidbody2D rb;
    private Sprite[] current;
    private float timer;
    private bool step;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        current = downFrames;
    }
    void Update()
    {
        Vector2 v = rb.linearVelocity;
        bool moving = v.sqrMagnitude > 0.01f;

        if (moving)
        {
            if (Mathf.Abs(v.x) > Mathf.Abs(v.y))
            {
                current = sideFrames;
                if (v.x < 0) sr.flipX = true;
                else sr.flipX = false;
            }
            else
            {
                if (v.y > 0) current = upFrames;
                if  (v.y < 0) current = downFrames;
                sr.flipX = false;
            }
            
            timer += Time.deltaTime;
            if (timer > frameTime)
            {
                timer = 0;
                step = !step;
            }
            sr.sprite = current[step ? 1 : 2];
        }

        else
        {
            timer = 0;
            sr.sprite = current[0];
        }
    }
}
