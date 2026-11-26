using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RecipeInfoUI : MonoBehaviour
{
    [SerializeField] private Inventory inventory;
    [SerializeField] private GameObject content;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI timeText;

    [SerializeField] private Image[] ingredientIcons;
    [SerializeField] private TextMeshProUGUI[] ingredientNames;
    [SerializeField] private TextMeshProUGUI[] ingredientHaves;

    private void Start()
    {
        Hide();
    }

    public void Show(Recipe recipe)
    {
        content.SetActive(true);
        icon.sprite = ItemDatabase.Instance.GetIcon(recipe.output);
        nameText.text = ItemDatabase.Instance.GetName(recipe.output);

        if (recipe.outputCount >= 2) nameText.text += " ×" + recipe.outputCount;
        timeText.text = recipe.craftTime + "초";
        for (int i = 0; i < ingredientIcons.Length; i++)
        {
            if (i < recipe.inputs.Length)
            {
                ingredientIcons[i].gameObject.SetActive(true);
                ingredientNames[i].gameObject.SetActive(true);
                ingredientHaves[i].gameObject.SetActive(true);

                var item = recipe.inputs[i];
                ingredientIcons[i].sprite = ItemDatabase.Instance.GetIcon(item);
                ingredientNames[i].text = ItemDatabase.Instance.GetName(item) + " " + recipe.inputCounts[i];
                ingredientHaves[i].text = "보유 " + inventory.Count(item);
            }
            else
            {
                ingredientIcons[i].gameObject.SetActive(false);
                ingredientNames[i].gameObject.SetActive(false);
                ingredientHaves[i].gameObject.SetActive(false);
            }
        }
    }

    public void Hide()
    {
        content.SetActive(false);
    }
}
