
using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    [Header("Ingredient Counts")]
    public int blueCount = 0;
    public int yellowCount = 0;
    public int greenCount = 0;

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
    }

    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.tabKey.wasPressedThisFrame)
        {
            ToggleInventory();
        }
    }

    // Add an ingredient to the inventory.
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
    }

    // Show or hide the inventory.
    public void ToggleInventory()
    {
        inventoryOpen = !inventoryOpen;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(inventoryOpen);
        }

        UpdateInventoryUI();
    }

    // Update the displayed ingredient counts.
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
                potionText.text = "Active Potion: " +
                    activePot.potionName;
            else
                potionText.text = "Active Potion: None";
        }
    }

    // Check whether the player has enough ingredients.
    public bool HasIngredients(PotionRecipe recipe)
    {
        if (recipe == null)
            return false;

        return blueCount >= recipe.blueRequired
            && yellowCount >= recipe.yellowRequired
            && greenCount >= recipe.greenRequired;
    }

    // Craft a potion if the player has enough ingredients.
    public bool CraftPotion(PotionRecipe recipe)
    {
        if (!HasIngredients(recipe))
        {
            Debug.Log("Not enough ingredients!");
            return false;
        }

        // Remove the required ingredients.
        blueCount -= recipe.blueRequired;
        yellowCount -= recipe.yellowRequired;
        greenCount -= recipe.greenRequired;

        // Set the newly crafted potion as active.
        activePot = recipe;

        Debug.Log("Crafted " + recipe.potionName);

        UpdateInventoryUI();

        return true;
    }

    // Check whether the player currently has a specific potion.
    public bool HasPotion(PotionRecipe recipe)
    {
        return activePot == recipe;
    }

    // Consume the active potion.
    public bool UseActivePotion()
    {
        if (activePot == null)
        {
            Debug.Log("No active potion to use!");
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

    // Consume the potion only if it matches the required recipe.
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
