using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmuletManager : MonoBehaviour
{
    Dictionary<AmuletData, Amulet> equippedAmulets = new();
    public List<Amulet> GetAmulets() => new List<Amulet>(equippedAmulets.Values);
    public event Action<Amulet> AmuletAdded;   // Solo se lanza con amuletos que no estaban equipados

    public void AddAmulet(AmuletData amulet)
    {
        Discovery.AddCharm(amulet);
        if (equippedAmulets.ContainsKey(amulet))                    // If the Amulet is on the dictionary, just increment its number of stacks.
        {
            equippedAmulets[amulet].Earn();
        }
        else                                                        // If the Amulet isn't on the dictionary yet (new), create a new entry.
        {
            Amulet newAmulet = amulet.CreateInstance();
            equippedAmulets.Add(amulet, newAmulet);

            AmuletAdded?.Invoke(newAmulet);
        }
    }

    public void RemoveAmulet(AmuletData amulet) 
    {
        if (equippedAmulets.ContainsKey(amulet))                    // If the amulet you want to remove is on the dictionary, decrement its stacks on one.
        {
            equippedAmulets[amulet].Lose();

            if (equippedAmulets[amulet].Stacks <= 0)                // Also, if the stacks reach zero, delete that amulet from the dictionary.
            {
                Amulet removedAmulet = equippedAmulets[amulet];
                equippedAmulets.Remove(amulet);
                removedAmulet.Unequip();
            }
        }
        else
        {
            Debug.Log("The amulet you tried to remove doesn't exist on the Dictionary");
        }
    }

    // After the action of the player and before the enemies
    public IEnumerator PlayerActed()
    {
        foreach (Amulet amulet in GetAmulets())
        {
            if (GameManager.Instance.IsInTransition) { yield break; }
            yield return amulet.OnPlayerActed();
        }
    }

    // After the enemies and before the previews of the next turn
    public void EndTurn(MovingPlayer player)
    {
        if (GameManager.Instance.IsInTransition) { return; }

        foreach (Amulet amulet in GetAmulets()) { amulet.OnTurnEnded(player); }
    }

    public void CancelPrepared()
    {
        foreach (Amulet amulet in equippedAmulets.Values) { amulet.CancelPrepared(); }
    }

    public void HurryAll()
    {
        foreach (Amulet amulet in equippedAmulets.Values) { amulet.Hurry(); }
    }

    public void ClearAll()
    {
        foreach (Amulet amulet in equippedAmulets.Values)
        {
            amulet.Unequip();
        }

        equippedAmulets.Clear();
    }
}
