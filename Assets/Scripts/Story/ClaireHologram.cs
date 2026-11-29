using UnityEngine;

public class ClaireHologram : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.05f;

    private Vector3 basePos;
    private float nextFlicker;
    private float flickerEnd;

    private void Start()
    {
        basePos = transform.localPosition;
        nextFlicker = Time.unscaledTime + Random.Range(2f, 5f);
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        transform.localPosition = basePos + new Vector3(0f, Mathf.Sin(t * bobSpeed) * bobHeight, 0f);

        if (t > nextFlicker)
        {
            flickerEnd = t + Random.Range(0.05f, 0.12f);
            nextFlicker = t + Random.Range(2f, 5f);
        }

        float alpha = DialogueManager.Busy ? 0.9f : 0.65f;
        if (t < flickerEnd) alpha = 0.2f;

        Color c = sr.color;
        c.a = alpha;
        sr.color = c;
    }
}
