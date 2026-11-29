using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingWindow : MonoBehaviour
{
    public static BuildingWindow Instance;

    [SerializeField] private Inventory inventory;
    [SerializeField] private Transform player;
    [SerializeField] private float range = 12f;
    [SerializeField] private GameObject characterWindow;
    [SerializeField] private GameObject[] craftArea;
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI title;

    [SerializeField] private GameObject infoSection;
    [SerializeField] private TextMeshProUGUI infoText;

    [SerializeField] private GameObject workSection;
    [SerializeField] private ItemSlotUI[] inputSlots;
    [SerializeField] private Image progressBar;
    [SerializeField] private ItemSlotUI outputSlot;

    [SerializeField] private GameObject fuelSection;
    [SerializeField] private ItemSlotUI fuelSlot;
    [SerializeField] private Image fuelBar;

    [SerializeField] private GameObject filterSection;
    [SerializeField] private Toggle filterToggle;
    [SerializeField] private ItemSlotUI filterSlot;
    [SerializeField] private TextMeshProUGUI filterHint;

    [SerializeField] private GameObject recipeSection;
    [SerializeField] private Transform recipeParent;
    [SerializeField] private RecipeChoiceUI recipePrefab;

    [SerializeField] private GameObject storageSection;
    [SerializeField] private Transform storageParent;
    [SerializeField] private ItemSlotUI slotPrefab;

    private Building current;
    private bool open;
    private bool pickingFilter;
    private List<ItemSlotUI> storageUIs = new List<ItemSlotUI>();
    private List<RecipeChoiceUI> recipeUIs = new List<RecipeChoiceUI>();

    public bool IsOpen => open;

    private void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    private void Start()
    {
        for (int i = 0; i < inputSlots.Length; i++)
        {
            inputSlots[i].Setup(i, OnInputClicked, OnSlotDropped, false);
        }
        outputSlot.Setup(0, OnOutputClicked, OnSlotDropped, false);
        fuelSlot.Setup(0, OnFuelClicked, OnSlotDropped, false);
        filterSlot.Setup(0, OnFilterSlotClicked, OnSlotDropped, false);
        filterSlot.SetDraggable(false);
        filterToggle.onValueChanged.AddListener(OnFilterToggled);

        foreach (var recipe in RecipeBook.All)
        {
            if (!recipe.assembler) continue;
            RecipeChoiceUI choice = Instantiate(recipePrefab, recipeParent);
            choice.Setup(recipe, this);
            recipeUIs.Add(choice);
        }
    }

    public void Open(Building b)
    {
        current = b;
        open = true;
        pickingFilter = false;

        characterWindow.SetActive(true);
        SoundManager.Instance.Play(SoundManager.Instance.open, 0.6f);
        foreach (var go in craftArea) go.SetActive(false);
        panel.SetActive(true);

        workSection.SetActive(b.HasWork);
        fuelSection.SetActive(b.UsesFuel);
        filterSection.SetActive(b.HasFilter);
        recipeSection.SetActive(b.HasRecipe);
        storageSection.SetActive(b.HasStorage);
        infoSection.SetActive(b.InfoText != "");

        if (b is Inserter)
        {
            filterToggle.SetIsOnWithoutNotify(((Inserter)b).UseFilter);
        }

        BuildStorage();
        Refresh();
    }

    public void Close()
    {
        open = false;
        current = null;
        pickingFilter = false;
        panel.SetActive(false);
        foreach (var go in craftArea) go.SetActive(true);
        characterWindow.SetActive(false);
        ClearStorage();
    }

    private void Update()
    {
        if (!open) return;

        if (current == null || !characterWindow.activeSelf ||
            Vector2.Distance(player.position, current.transform.position) > range)
        {
            Close();
            return;
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PauseMenu.EscFrame = Time.frameCount;
            Close();
            return;
        }

        Refresh();
    }

    private void Refresh()
    {
        title.text = current.DisplayName;

        if (infoSection.activeSelf) infoText.text = current.InfoText;

        if (workSection.activeSelf)
        {
            ItemStack[] inputs = current.InputSlots;
            for (int i = 0; i < inputSlots.Length; i++)
            {
                bool show = i < inputs.Length;
                inputSlots[i].gameObject.SetActive(show);
                if (show) inputSlots[i].Show(inputs[i]);
            }

            progressBar.fillAmount = current.Progress01;

            ItemStack output = current.OutputSlot;
            outputSlot.gameObject.SetActive(output != null);
            if (output != null) outputSlot.Show(output);
        }

        if (fuelSection.activeSelf)
        {
            fuelSlot.Show(current.FuelSlot);
            fuelBar.fillAmount = current.Fuel01;
        }

        if (filterSection.activeSelf && current is Inserter)
        {
            Inserter inserter = (Inserter)current;
            filterSlot.ShowSingle(inserter.FilterItem);
            filterHint.text = pickingFilter ? "아이템 선택" : "";
        }

        if (recipeSection.activeSelf && current is Assembler)
        {
            Assembler assembler = (Assembler)current;
            foreach (var choice in recipeUIs)
            {
                choice.SetSelected(choice.Recipe == assembler.CurrentRecipe);
            }
        }

        if (storageSection.activeSelf)
        {
            ItemStack[] slots = current.StorageSlots;
            for (int i = 0; i < storageUIs.Count && i < slots.Length; i++)
            {
                storageUIs[i].Show(slots[i]);
            }
        }
    }

    private void BuildStorage()
    {
        ClearStorage();
        if (!current.HasStorage) return;

        ItemStack[] slots = current.StorageSlots;
        for (int i = 0; i < slots.Length; i++)
        {
            ItemSlotUI ui = Instantiate(slotPrefab, storageParent);
            ui.Setup(i, OnStorageClicked, OnSlotDropped, false);
            storageUIs.Add(ui);
        }
    }

    private void ClearStorage()
    {
        foreach (var ui in storageUIs)
        {
            Destroy(ui.gameObject);
        }
        storageUIs.Clear();
    }

    public bool HandleInventoryClick(int index)
    {
        ItemStack stack = inventory.slots[index];
        if (stack.IsEmpty) return false;

        if (pickingFilter && current is Inserter)
        {
            Inserter inserter = (Inserter)current;
            inserter.FilterItem = stack.type;
            inserter.UseFilter = true;
            filterToggle.SetIsOnWithoutNotify(true);
            pickingFilter = false;
            return true;
        }

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            int moved = 0;
            while (moved < stack.count && current.CanAcceptManual(stack.type))
            {
                current.Insert(stack.type);
                moved++;
            }
            if (moved > 0) inventory.Remove(stack.type, moved);
            return true;
        }

        return false;
    }

    public void OnDropToBuilding()
    {
        DragManager.Instance.DropOnBuilding(current);
    }

    private void OnSlotDropped(int index)
    {
        DragManager.Instance.DropOnBuilding(current);
    }

    private void OnInputClicked(int index)
    {
        ItemStack[] inputs = current.InputSlots;
        if (index >= inputs.Length || inputs[index].IsEmpty) return;
        inputs[index].count = inventory.Add(inputs[index].type, inputs[index].count);
    }

    private void OnOutputClicked(int index)
    {
        ItemStack output = current.OutputSlot;
        if (output == null || output.IsEmpty) return;
        output.count = inventory.Add(output.type, output.count);
    }

    private void OnFuelClicked(int index)
    {
        if (current is FueledBuilding) ((FueledBuilding)current).TakeFuel(inventory);
    }

    private void OnFilterSlotClicked(int index)
    {
        pickingFilter = !pickingFilter;
    }

    private void OnFilterToggled(bool on)
    {
        if (current is Inserter) ((Inserter)current).UseFilter = on;
    }

    private void OnStorageClicked(int index)
    {
        if (current is Chest) ((Chest)current).TakeSlot(index, inventory);
    }

    public void ChooseRecipe(Recipe recipe)
    {
        if (current is Assembler) ((Assembler)current).SetRecipe(recipe, inventory);
    }
}
