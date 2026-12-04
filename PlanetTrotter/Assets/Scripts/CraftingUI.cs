using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingUI : MonoBehaviour
{

    public TextMeshProUGUI selectedItemTitle;
    public Image selectedItemIcon;
    public TextMeshProUGUI selectedItemDescription;
    public TextMeshProUGUI requiredMaterialsText;
    public Button craftButton;

    public Button[] recipeButtons;

    private CraftingSystem craftingSystem;
    private int selectedRecipe = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        craftingSystem = GetComponent<CraftingSystem>();

        RefreshRecipeButtons();

        SelectRecipe(0);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SelectRecipe(int recipeIndex)
    {
        selectedRecipe = recipeIndex;

        CraftingRecipe recipe = craftingSystem.recipes[selectedRecipe];

        selectedItemTitle.text = recipe.itemName;
        selectedItemIcon.color = recipe.iconColor;
        selectedItemDescription.text = recipe.description;

        if (recipe.requiredMaterials.Length == 0)
        {
            requiredMaterialsText.text = "None";
        }
        else
        {
            requiredMaterialsText.text = "";

            foreach (InventoryItem material in recipe.requiredMaterials)
            {
                int ownedQuantity = craftingSystem.GetMaterialQuantity(material.itemType);

                string materialColor;

                if (ownedQuantity >= material.quantity)
                {
                    materialColor = "green";
                }
                else
                {
                    materialColor = "red";
                }

                craftButton.interactable = craftingSystem.CanCraft(selectedRecipe);

                requiredMaterialsText.text += "<color=" + materialColor + ">" + material.itemType + ": " + ownedQuantity + " / " + material.quantity + "</color>\n";
            }
        }
    }

    public void RefreshRecipeButtons()
    {
        for (int i = 0; i < recipeButtons.Length; i++)
        {
            if (craftingSystem.CanCraft(i))
            {
                recipeButtons[i].image.color = Color.white;
            }
            else
            {
                recipeButtons[i].image.color = Color.gray;
            }
        }
    }

    public void CraftSelectedRecipe()
    {
        craftingSystem.CraftItem(selectedRecipe);

        RefreshRecipeButtons();

        SelectRecipe(selectedRecipe);
    }
}
