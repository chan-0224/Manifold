using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;

    [SerializeField] private GameObject panel;
    [SerializeField] private Image portrait;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI bodyText;
    [SerializeField] private GameObject nextMark;
    [SerializeField] private Sprite[] clairePortraits;
    [SerializeField] private Sprite lucasPortrait;
    [SerializeField] private float charDelay = 0.03f;

    private DialogueLine[] lines;
    private int index;
    private Action onDone;
    private Coroutine typing;
    private bool isTyping;
    private int closedFrame = -1;
    private float glitch;

    public bool IsOpen { get; private set; }
    public static bool Busy => Instance != null && (Instance.IsOpen || Instance.closedFrame == Time.frameCount);

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    public void SetGlitch(float amount)
    {
        glitch = Mathf.Clamp01(amount);
    }

    public void Show(DialogueLine[] lines, Action onDone)
    {
        if (lines == null || lines.Length == 0)
        {
            onDone?.Invoke();
            return;
        }

        this.lines = lines;
        this.onDone = onDone;
        index = 0;
        IsOpen = true;
        panel.SetActive(true);
        Tooltip.Instance.Hide();
        Time.timeScale = 0f;
        ShowLine();
    }

    private void ShowLine()
    {
        DialogueLine line = lines[index];

        Sprite face = null;
        if (line.speaker == Speaker.Claire)
        {
            nameText.text = "클레어";
            int e = (int)line.expression;
            if (clairePortraits != null && e < clairePortraits.Length) face = clairePortraits[e];
        }
        else
        {
            nameText.text = "루카스";
            face = lucasPortrait;
        }

        portrait.sprite = face;
        portrait.enabled = face != null;
        portrait.color = Color.white;

        bodyText.text = line.text;
        bodyText.maxVisibleCharacters = 0;
        nextMark.SetActive(false);
        typing = StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        isTyping = true;
        bodyText.ForceMeshUpdate();
        int total = bodyText.textInfo.characterCount;

        for (int i = 0; i <= total; i++)
        {
            bodyText.maxVisibleCharacters = i;
            yield return new WaitForSecondsRealtime(charDelay);
        }

        isTyping = false;
        nextMark.SetActive(true);
    }

    private void Update()
    {
        if (!IsOpen) return;

        if (lines[index].speaker == Speaker.Claire && portrait.enabled)
        {
            bool flicker = UnityEngine.Random.value < glitch * 0.08f;
            portrait.color = new Color(1f, 1f, 1f, flicker ? 0.35f : 1f);
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                StopCoroutine(typing);
                bodyText.maxVisibleCharacters = 99999;
                isTyping = false;
                nextMark.SetActive(true);
            }
            else
            {
                index++;
                if (index >= lines.Length) Close();
                else ShowLine();
            }
        }
    }

    private void Close()
    {
        panel.SetActive(false);
        IsOpen = false;
        closedFrame = Time.frameCount;
        Time.timeScale = 1f;

        Action done = onDone;
        onDone = null;
        done?.Invoke();
    }
}
