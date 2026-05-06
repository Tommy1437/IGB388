using UnityEngine;

public class BloodMana : MonoBehaviour
{
    public int maxMana = 100;
    public int currentMana = 100;

    public bool HasEnoughMana(int cost)
    {
        return currentMana >= cost;
    }

    public bool SpendMana(int cost)
    {
        if (currentMana < cost)
        {
            Debug.Log("Not enough blood mana.");
            return false;
        }

        currentMana -= cost;
        Debug.Log("Blood Mana: " + currentMana + " / " + maxMana);
        return true;
    }

    public void RestoreMana(int amount)
    {
        currentMana += amount;

        if (currentMana > maxMana)
            currentMana = maxMana;

        Debug.Log("Restored Blood Mana: +" + amount + " | " + currentMana + " / " + maxMana);
    }
}