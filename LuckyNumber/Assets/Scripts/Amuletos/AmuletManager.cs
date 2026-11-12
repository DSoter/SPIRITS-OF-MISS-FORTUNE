using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmuletManager : MonoBehaviour
{
    private List<Amulet> equipedAmulets = new List<Amulet>();
    [SerializeField] private Dictionary<string, GameObject> amuletDic;
    public bool nekoEquipped;

    public int TriggerNeko(int coins)
    {
        if (nekoEquipped)
        {
            foreach(var amulet in equipedAmulets)
            {
                if(amulet.Tipo == Amulet.amuletType.Neko)
                {
                    return amulet.ActivateIntIntPasive(coins);
                }
            }
        }
        return coins;
    }
    public void AddAmulet(string key)
    {
        GameObject obj = amuletDic[key];
        Amulet amulet = obj.GetComponent<Amulet>();
        foreach( Amulet amuletEquiped in equipedAmulets)
        {
            if(amuletEquiped != null)
            {
                if(amulet.Tipo == amuletEquiped.Tipo) { 
                    amuletEquiped.NumberOfStacks++;
                    return;
                
                }

            }
        }
        equipedAmulets.Add(amulet);
        if(amulet.Tipo == Amulet.amuletType.Neko) { 
            nekoEquipped = true;
        }
        Instantiate(obj, gameObject.transform);
        obj.gameObject.GetComponent<Amulet>().NumberOfStacks = 1;
    }
    public IEnumerator ChangeNumber(int number)
    {
        foreach(Amulet amulet in equipedAmulets)
        {
            amulet.ChangeTurn(number);
            yield return new WaitForSeconds(0.01f);
        }
    }
}
