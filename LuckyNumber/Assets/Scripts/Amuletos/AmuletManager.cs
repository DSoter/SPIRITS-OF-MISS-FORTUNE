using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmuletManager : MonoBehaviour
{
    [SerializeField] List<GameObject> equipedAmulets = new List<GameObject>();
    [SerializeField] private Dictionary<string, GameObject> amuletDic;

    public bool nekoEquipped;

    public int TriggerNeko(int coins)
    {
        if (nekoEquipped)
        {
            foreach(var obj in equipedAmulets)
            {
                Amulet amulet = obj.GetComponent<Amulet>();
                if(amulet.Tipo == Amulet.AmuletType.Neko)
                {
                    return amulet.ActivatePasive(coins);
                }
            }
        }
        return coins;
    }
    public void AddAmulet(string key)
    {
        GameObject obj = amuletDic[key];
        Amulet amulet = obj.GetComponent<Amulet>();
        Debug.Log(key);

        foreach( GameObject objeto in equipedAmulets)
        {
            Amulet amuletEquiped = objeto.GetComponent<Amulet>();
            if(amuletEquiped != null)
            {
                if(amulet.Tipo == amuletEquiped.Tipo) { 
                    amuletEquiped.NumberOfStacks++;
                    amuletEquiped.IsObtained();
                    Debug.Log($"Numero de stacks = {amuletEquiped.NumberOfStacks}");
                    return;  
                }

            }
        }
        Debug.Log(amulet.Tipo);
        
        if(amulet.Tipo == Amulet.AmuletType.Neko) { 
            nekoEquipped = true;
        }
        GameObject newAmulet = Instantiate(obj, gameObject.transform);
        equipedAmulets.Add(newAmulet);
        newAmulet.GetComponent<Amulet>().NumberOfStacks = 1;
        newAmulet.GetComponent<Amulet>().IsObtained();
    }
    public void ClearAmulets()
    {
        equipedAmulets.Clear();
    }
    public IEnumerator ChangeNumber(int number)
    {
        foreach(GameObject obj in equipedAmulets)
        {
            Amulet amulet = obj.GetComponent<Amulet>();
            Debug.Log("Amuleto pasado el turno");
            amulet.ChangeTurn(number);
            yield return new WaitForSeconds(0.01f);
        }
    }
}
