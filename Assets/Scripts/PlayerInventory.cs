

using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [Header("Ingredient Counts")]
    public int blueCount = 0;
    public int yellowCount = 0;
    public int greenCount = 0;

    [Header("Potion Recipes")]
    public PotionRecipe[] recipes;

    [Header("Recipe Selection UI")]
    public TMP_Text recipeText;

    private int selectedRecipeIndex = 0;

    [Header("Active Potion")]
    public PotionRecipe activePot;

    [Header("Inventory UI")]
    public GameObject inventoryPanel;
    public TMP_Text blueText;
    public TMP_Text yellowText;
    public TMP_Text greenText;
    public TMP_Text potionText;

    private bool inventoryOpen = false;

    private void Start()
    {
        UpdateInventoryUI();
        UpdateRecipeUI();
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }

        // Change recipe only while inventory is open.
        if (inventoryOpen)
        {
            if (Keyboard.current.aKey.wasPressedThisFrame)
            {
                SelectPreviousRecipe();
            }

            if (Keyboard.current.dKey.wasPressedThisFrame)
            {
                SelectNextRecipe();
            }

            if (Keyboard.current.cKey.wasPressedThisFrame)
            {
                CraftSelectedPotion();
            }
        }

        // Drink active potion.
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            UseActivePotion();
        }
    }

    public void AddIngredient(IngredientType ingredient)
    {
        switch (ingredient)
        {
            case IngredientType.Blue:
                blueCount++;
                break;

            case IngredientType.Yellow:
                yellowCount++;
                break;

            case IngredientType.Green:
                greenCount++;
                break;
        }

        UpdateInventoryUI();

        Debug.Log("Collected " + ingredient);
    }

    public void ToggleInventory()
    {
        inventoryOpen = !inventoryOpen;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(inventoryOpen);
        }

        UpdateInventoryUI();
        UpdateRecipeUI();
    }

    public void UpdateInventoryUI()
    {
        if (blueText != null)
            blueText.text = "Blue: " + blueCount;

        if (yellowText != null)
            yellowText.text = "Yellow: " + yellowCount;

        if (greenText != null)
            greenText.text = "Green: " + greenCount;

        if (potionText != null)
        {
            if (activePot != null)
                potionText.text =
                    "Active Potion: " + activePot.potionName;
            else
                potionText.text = "Active Potion: None";
        }
    }

    public bool HasIngredients(PotionRecipe recipe)
    {
        if (recipe == null)
            return false;

        return blueCount >= recipe.blueRequired
            && yellowCount >= recipe.yellowRequired
            && greenCount >= recipe.greenRequired;
    }

    public bool CraftPotion(PotionRecipe recipe)
    {
        if (recipe == null)
        {
            Debug.LogWarning("No recipe assigned!");
            return false;
        }

        if (activePot != null)
        {
            Debug.Log("You already have an active potion!");
            return false;
        }

        if (!HasIngredients(recipe))
        {
            Debug.Log("Not enough ingredients for " +
                recipe.potionName);
            return false;
        }

        blueCount -= recipe.blueRequired;
        yellowCount -= recipe.yellowRequired;
        greenCount -= recipe.greenRequired;

        activePot = recipe;

        Debug.Log("Crafted " + recipe.potionName);

        UpdateInventoryUI();

        return true;
    }

    public void CraftSelectedPotion()
    {
        if (recipes == null || recipes.Length == 0)
        {
            Debug.LogWarning("No potion recipes assigned!");
            return;
        }

        CraftPotion(recipes[selectedRecipeIndex]);
    }

    public void SelectNextRecipe()
    {
        if (recipes == null || recipes.Length == 0)
            return;

        selectedRecipeIndex++;

        if (selectedRecipeIndex >= recipes.Length)
        {
            selectedRecipeIndex = 0;
        }

        UpdateRecipeUI();
    }

    public void SelectPreviousRecipe()
    {
        if (recipes == null || recipes.Length == 0)
            return;

        selectedRecipeIndex--;

        if (selectedRecipeIndex < 0)
        {
            selectedRecipeIndex = recipes.Length - 1;
        }

        UpdateRecipeUI();
    }

    private void UpdateRecipeUI()
    {
        if (recipeText == null)
            return;

        if (recipes == null || recipes.Length == 0)
        {
            recipeText.text = "No recipes available";
            return;
        }

        PotionRecipe recipe = recipes[selectedRecipeIndex];

        if (recipe == null)
        {
            recipeText.text = "Missing recipe";
            return;
        }

        recipeText.text =
            "Selected Recipe: " + recipe.potionName +
            "\nA / D: Change Recipe" +
            "\nC: Craft";
    }

    public bool HasPotion(PotionRecipe recipe)
    {
        return activePot == recipe;
    }

    public bool UseActivePotion()
    {
        if (activePot == null)
        {
            Debug.Log("No active potion!");
            return false;
        }

        PlayerPotionEffects effects =
            GetComponent<PlayerPotionEffects>();

        if (effects == null)
        {
            Debug.LogError(
                "Player is missing PlayerPotionEffects!");
            return false;
        }

        effects.ApplyPotion(activePot);

        Debug.Log("Used " + activePot.potionName);

        activePot = null;

        UpdateInventoryUI();

        return true;
    }

    public bool UsePotionFor(PotionRecipe requiredPotion)
    {
        if (!HasPotion(requiredPotion))
        {
            Debug.Log("You need the correct potion!");
            return false;
        }

        return UseActivePotion();
    }
}
