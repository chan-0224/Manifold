using TMPro;
using UnityEngine;

public class Tooltip : MonoBehaviour
{
    public static Tooltip Instance;

    [SerializeField] private RectTransform panel;
    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Vector2 offset = new Vector2(18f, -18f);

    private void Awake()
    {

        Instance = this;

        panel.gameObject.SetActive(false);
    }

    public void Show(string message)
    {

        text.text = message;
        panel.gameObject.SetActive(true);
    }

    public void Hide()
    {

        panel.gameObject.SetActive(false);
    }

    private void Update()
    {




        if (panel.gameObject.activeSelf) panel.position = (Vector2)Input.mousePosition + offset;
    }
}
