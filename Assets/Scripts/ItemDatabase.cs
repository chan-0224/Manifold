using UnityEngine;

public class ItemDatabase : MonoBehaviour
{
    public static ItemDatabase Instance;

    [SerializeField] private Sprite[] icons;

    private readonly string[] names =
    {
        "",
        "철광석", "구리광석", "석탄", "돌",
        "철판", "구리판", "강철판", "톱니바퀴", "구리선", "전자회로",
        "석재 용광로", "버너 채굴기", "운송 벨트", "버너 인서터", "철 상자", "조립기", "추진기 키트"
    };

    private void Awake()
    {
        Instance = this;
    }

    public Sprite GetIcon(ItemType type)
    {
        int i = (int)type;
        if (i >= 0 && i < icons.Length) return icons[i];
        return null;
    }

    public string GetName(ItemType type)
    {
        int i = (int)type;
        if (i >= 0 && i < names.Length) return names[i];
        return "";
    }
}
