using Mono.Cecil.Cil;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using UnityEngine;

public class CharacterAbilityManager : MonoBehaviour
{

    [SerializeField] int numberOfFaces;
    [SerializeField] int maxHealth;
    private int actualHealth;
    private List<DamageAbility> damageAbilitiesArray = new List<DamageAbility>();

    [SerializeField] GameObject emptyParent;

    [SerializeField] float timeBetweenAbilities; 

    [SerializeField] BaseDamageAbility defaultCharacterDefaultAbility;
    public int GetNumberOfFaces()
    {
        return numberOfFaces;
    }
    public void InitializeDefaultCharacter()
    {
        numberOfFaces = 6;
   
        DamageAbility punch = new(defaultCharacterDefaultAbility.abilityName, 
            defaultCharacterDefaultAbility.posibleFaces, defaultCharacterDefaultAbility.attackHitbox,
            defaultCharacterDefaultAbility.baseDamage, defaultCharacterDefaultAbility.tilesAffected);
        damageAbilitiesArray.Add(punch);
    }
    private void Awake()
    {
      InitializeDefaultCharacter();  
    }
    public IEnumerator ExecuteAbilities(int luckyNumber,Vector3 playerPosition, Vector3 lookingDirection)
    {
        Debug.Log("Está ejeutando habilidades");
        foreach (var ability in damageAbilitiesArray)
        {
            if (ability == null) { 
                Debug.Log("Es nulo");
            }
            else { 
                int[] Cara = ability.Face;
                Debug.Log(Cara.Length);
                if (ability.Face.Contains(luckyNumber))
                {
                    Debug.Log("Le el numero magico");
                    ExecuteDamageAbility(ability, playerPosition, lookingDirection);
                    yield return new WaitForSeconds(timeBetweenAbilities);
                }
            }
        }
    }

    public void ExecuteDamageAbility(DamageAbility ability, Vector3 playerPosition, Vector3 attackDirection)
    {
        Vector3 nuevaPosicion = new Vector3(playerPosition.x +1, playerPosition.y, playerPosition.z);
        Transform parent = Instantiate(emptyParent, playerPosition, Quaternion.identity).transform;
        GameObject attack = Instantiate(ability.attackHitbox, nuevaPosicion, Quaternion.identity, parent);
        Vector3 rotationVector = new Vector3(0, 0, attackDirection.y * (90) + (90 + attackDirection.x * (-90))*Mathf.Abs(attackDirection.x));
        parent.Rotate(rotationVector);

    }


}
