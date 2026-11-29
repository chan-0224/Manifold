using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RecipeButtonUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI countText;
    [SerializeField] private GameObject highlight;

    private Recipe recipe;
    private CraftingQueue craftingQueue;
    private RecipeInfoUI info;

    public void Setup(Recipe recipe, CraftingQueue craftingQueue, RecipeInfoUI info)
    {
        this.recipe = recipe;
        this.craftingQueue = craftingQueue;
        this.info = info;
        icon.sprite = ItemDatabase.Instance.GetIcon(recipe.output);
        countText.text = recipe.outputCount >= 2 ? "x"  + recipe.outputCount : "";
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        int times = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? 5 : 1;
        for (int i = 0; i < times; i++)
            craftingQueue.Enqueue(recipe);
        SoundManager.Instance.Play(SoundManager.Instance.click);
    }

    public void Refresh()
    {
        button.interactable = craftingQueue.CanCraft(recipe);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        highlight.SetActive(true);
        info.Show(recipe);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        highlight.SetActive(false);
        info.Hide();
    }
}
