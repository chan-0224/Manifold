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
    private float burstTime;
    private string shownText;
    private Vector2 portraitPos;
    private const string Noise = "#%&*@$=+?/";

    public bool IsOpen { get; private set; }
    public static bool Busy
    {
        get
        {
            if (Instance == null) return false;
            return Instance.IsOpen || Instance.closedFrame == Time.frameCount;
        }
    }

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
        portraitPos = portrait.rectTransform.anchoredPosition;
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
            nameText.text = "클레어  <size=70%><color=#8b9bb4>C.L.A.I.R.E.</color></size>";
            int e = (int)line.expression;
            if (e < clairePortraits.Length) face = clairePortraits[e];
        }
        else
        {
            nameText.text = "루카스";
            face = lucasPortrait;
        }

        portrait.sprite = face;
        portrait.enabled = face != null;
        portrait.color = Color.white;
        portrait.rectTransform.anchoredPosition = portraitPos;

        bodyText.text = "";
        bodyText.maxVisibleCharacters = 99999;
        typing = StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        isTyping = true;
        string full = lines[index].text;
        bool claire = lines[index].speaker == Speaker.Claire;

        for (int i = 0; i <= full.Length; i++)
        {
            shownText = full.Substring(0, i);
            string text = shownText;
            if (claire && i < full.Length && UnityEngine.Random.value < glitch * 0.3f)
                text += "<color=#7fdcff>" + RandomNoise(UnityEngine.Random.Range(1, 3)) + "</color>";
            bodyText.text = text;
            if (i % 3 == 0 && i < full.Length && full[i] != ' ') SoundManager.Instance.Play(SoundManager.Instance.type, 0.25f);
            yield return new WaitForSecondsRealtime(charDelay);
        }

        shownText = full;
        bodyText.text = full;
        isTyping = false;
    }

    private string RandomNoise(int length)
    {
        string s = "";
        for (int i = 0; i < length; i++)
            s += Noise[UnityEngine.Random.Range(0, Noise.Length)];
        return s;
    }

    private string Scramble(string text)
    {
        char[] chars = text.ToCharArray();
        int count = Mathf.Min(3, chars.Length);
        for (int i = 0; i < count; i++)
        {
            int k = UnityEngine.Random.Range(0, chars.Length);
            if (chars[k] != ' ') chars[k] = Noise[UnityEngine.Random.Range(0, Noise.Length)];
        }
        return new string(chars);
    }

    private void Update()
    {
        if (!IsOpen) return;

        if (lines[index].speaker == Speaker.Claire)
        {
            if (burstTime <= 0f && UnityEngine.Random.value < glitch * 0.006f)
            {
                burstTime = UnityEngine.Random.Range(0.06f, 0.14f);
                SoundManager.Instance.PlayRandom(SoundManager.Instance.glitch, 0.4f);
            }

            if (burstTime > 0f)
            {
                burstTime -= Time.unscaledDeltaTime;
                portrait.rectTransform.anchoredPosition = portraitPos + new Vector2(UnityEngine.Random.Range(-8f, 8f), 0f);
                portrait.color = new Color(0.75f, 0.95f, 1f, 0.8f);
                if (!isTyping) bodyText.text = burstTime > 0f ? Scramble(shownText) : shownText;
            }
            else
            {
                portrait.rectTransform.anchoredPosition = portraitPos;
                portrait.color = Color.white;
            }
        }

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (isTyping)
            {
                StopCoroutine(typing);
                shownText = lines[index].text;
                bodyText.text = shownText;
                isTyping = false;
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
