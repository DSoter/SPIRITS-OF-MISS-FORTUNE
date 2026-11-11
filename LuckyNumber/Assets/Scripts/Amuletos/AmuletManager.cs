using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmuletManager : MonoBehaviour
{
    private List<Amulet> equipedAmulets;
    [SerializeField] private Dictionary<string, GameObject> amuletDic;

    public void AddAmulet(string key)
    {
        GameObject obj = amuletDic[key];
        Amulet amulet = obj.GetComponent<Amulet>();
        foreach( Amulet amulet1 in equipedAmulets)
        {
            if(amulet1 != null)
            {
                if(amulet.Tipo == amulet1.Tipo) { 
                    amulet.NumberOfStacks++;
                    return;
                
                }

            }
        }
        equipedAmulets.Add(amulet);
        Instantiate(obj, gameObject.transform);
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
