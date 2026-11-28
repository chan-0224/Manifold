using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RecipeChoiceUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Button button;
    [SerializeField] private Image icon;
    [SerializeField] private GameObject highlight;

    private Recipe recipe;
    private BuildingWindow window;

    public Recipe Recipe => recipe;

    public void Setup(Recipe recipe, BuildingWindow window)
    {
        this.recipe = recipe;
        this.window = window;
        icon.sprite = ItemDatabase.Instance.GetIcon(recipe.output);
        button.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        window.ChooseRecipe(recipe);
    }

    public void SetSelected(bool selected)
    {
        highlight.SetActive(selected);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        Tooltip.Instance.Show(ItemDatabase.Instance.GetName(recipe.output));
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Tooltip.Instance.Hide();
    }
}
