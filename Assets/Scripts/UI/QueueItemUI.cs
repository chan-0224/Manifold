using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class QueueItemUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image progressBar;
    [SerializeField] private Button button;
    [SerializeField] private TextMeshProUGUI countText;

    private int index;
    private CraftingQueue craftingQueue;

    public void Setup(int index, Recipe recipe, CraftingQueue craftingQueue, int count)
    {
        this.index = index;
        this.craftingQueue = craftingQueue;
        icon.sprite = ItemDatabase.Instance.GetIcon(recipe.output);
        countText.text = count > 1 ? count.ToString() : "";
        progressBar.fillAmount = 0;
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        craftingQueue.Cancel(index);
    }

    public void SetProgress(float progress)
    {
        progressBar.fillAmount = progress;
    }
}
