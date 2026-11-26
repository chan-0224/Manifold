using UnityEngine;
using UnityEngine.UI;

public class QueueItemUI : MonoBehaviour
{
    [SerializeField] private Image icon;
    [SerializeField] private Image progressBar;
    [SerializeField] private Button button;

    private int index;
    private CraftingQueue craftingQueue;

    public void Setup(int index, Recipe recipe, CraftingQueue craftingQueue)
    {
        this.index = index;
        this.craftingQueue = craftingQueue;
        icon.sprite = ItemDatabase.Instance.GetIcon(recipe.output);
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
