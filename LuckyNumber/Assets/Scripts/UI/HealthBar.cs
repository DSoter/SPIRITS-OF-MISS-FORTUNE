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

        CharacterAbilityManager.onHealthModified += ManageHealth;
        CharacterAbilityManager.onMaxHealthModified += ManageAddMaxHealth;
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

    public void ManageAddMaxHealth(int newMaxHealth)
    {
        Heart newHeart = Instantiate(heartPrefab).GetComponent<Heart>();
        newHeart.transform.SetParent(transform, false);
        newHeart.transform.SetSiblingIndex(0);

        heartList.Insert(0, newHeart);

        currentHealth++;
    }

    // ======================================================================

    private void OnEnable()
    {
        CharacterAbilityManager.onHealthModified -= ManageHealth;
        CharacterAbilityManager.onMaxHealthModified -= ManageAddMaxHealth;
    }

    private void OnDisable()
    {
        CharacterAbilityManager.onHealthModified -= ManageHealth;
        CharacterAbilityManager.onMaxHealthModified -= ManageAddMaxHealth;
    }
}
