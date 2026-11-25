using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private GameObject heartPrefab;
    private int currentHealth;
    private int currentMaxHealth;
    private List<Heart> heartList = new List<Heart>();

    private void Start()
    {
        currentHealth = GameManager.Instance.characterAbilityManager.ActualHealth;
        currentMaxHealth = GameManager.Instance.characterAbilityManager.MaxHealth;

        Debug.Log($"Health Bar - Current Health: {currentHealth}");
        Debug.Log($"Health Bar - Max Health: {currentMaxHealth}");

        for (int i = 0; i < currentHealth; i++) 
        {
            Heart heart = Instantiate(heartPrefab).GetComponent<Heart>();
            heart.transform.SetParent(transform, false);
            heartList.Add(heart);
        }

        for (int i = currentHealth; i < currentMaxHealth; i++)
        {
            Heart heart = Instantiate(heartPrefab).GetComponent<Heart>();
            heart.Hurt();
            heart.transform.SetParent(transform, false);
            heartList.Add(heart);
        }

        //CharacterAbilityManager.onHealthModified += ManageHealth;
        //CharacterAbilityManager.onMaxHealthModified += ManageMaxHealth;
    }

    public void ManageHealth(int newHealth)
    {
        Debug.Log($"New Health: {newHealth}");

        int amount = currentHealth - newHealth;

        if(amount > 0)
        {
            Damage(amount);
        }
        else
        {
            Heal(-amount);
        }
    }

    public void Damage(int amount)
    {
        for(int i = currentHealth - amount ; i < currentHealth ; i++)
        {
            Debug.Log($"Damage Heart nº {i}");
            heartList[i].Hurt();
        }

        currentHealth -= amount;
    }

    public void Heal(int amount) 
    {
        for (int i = currentHealth ; i < currentHealth + amount ; i++)
        {
            heartList[i].Regenerate();
        }

        currentHealth += amount;
    }

    public void ManageMaxHealth(int newMaxHealth)
    {

        if (newMaxHealth > currentMaxHealth)                                        // When gaining max health
        {
            for(int i = 0 ; i < newMaxHealth - currentMaxHealth ; i++)
            {
                Heart newHeart = Instantiate(heartPrefab).GetComponent<Heart>();
                newHeart.transform.SetParent(transform, false);
                newHeart.transform.SetSiblingIndex(0);

                heartList.Insert(0, newHeart);

                currentHealth++;
            }

        }

        if(newMaxHealth < currentMaxHealth)                                         // When losing max health
        {
            for (int i = currentMaxHealth - 1 ; i > newMaxHealth - 1 ; i--)
            {
                Heart lostHeart = heartList[i];

                heartList.Remove(lostHeart);
                Destroy(lostHeart.gameObject);
            }

            if(newMaxHealth < currentHealth)              // Lose health if the new number of hearts is lower than the actual health
            {
                currentHealth = newMaxHealth;
            }
        }

        currentMaxHealth = newMaxHealth;    // Update the internal value
    }

    // ======================================================================

    private void OnEnable()
    {
        CharacterAbilityManager.onHealthModified += ManageHealth;
        CharacterAbilityManager.onMaxHealthModified += ManageMaxHealth;
    }

    private void OnDisable()
    {
        CharacterAbilityManager.onHealthModified -= ManageHealth;
        CharacterAbilityManager.onMaxHealthModified -= ManageMaxHealth;
    }
}
