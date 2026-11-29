using UnityEngine;

public class ClaireHologram : Building
{
    [SerializeField] private Vector2Int startOrigin = new Vector2Int(26, 12);
    [SerializeField] private SpriteRenderer holo;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.04f;

    private Vector3 basePos;
    private float nextFlicker;
    private float flickerEnd;

    public override string DisplayName => "클레어";
    public override string InfoText => "C.L.A.I.R.E.\n노새 탑재 AI";
    public override bool CanDeconstruct => false;

    private void Start()
    {
        Init(startOrigin, Vector2Int.one, Direction.Up);
        MapManager.Instance.SetArea(startOrigin, Vector2Int.one, this);
        basePos = holo.transform.localPosition;
        nextFlicker = Time.unscaledTime + Random.Range(2f, 5f);
    }

    public override void OnTick()
    {
    }

    private void Update()
    {
        float t = Time.unscaledTime;
        holo.transform.localPosition = basePos + new Vector3(0f, Mathf.Sin(t * bobSpeed) * bobHeight, 0f);

        if (t > nextFlicker)
        {
            flickerEnd = t + Random.Range(0.05f, 0.12f);
            nextFlicker = t + Random.Range(2f, 5f);
        }

        float alpha = DialogueManager.Busy ? 1f : 0.8f;
        if (t < flickerEnd) alpha = 0.25f;

        Color c = holo.color;
        c.a = alpha;
        holo.color = c;
    }
}
