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
    private PreviewManager previewManager;
    private int actualHealth;
    private List<DamageAbility> damageAbilitiesArray = new List<DamageAbility>();

    [SerializeField] GameObject emptyParent;

    [SerializeField] float timeBetweenAbilities; 

    [SerializeField] BaseDamageAbility defaultCharacterDefaultAbility;
    [SerializeField] BaseDamageAbility defaultCharacterStrongerAbility;
    public int GetNumberOfFaces()
    {
        return numberOfFaces;
    }
    public void InitializeDefaultCharacter()
    {
        numberOfFaces = 6;
        int[] posibleFacesNormalAttack = { 3 };
        int[] posibleFacesStrongAttack = {6};
        DamageAbility punch = new(defaultCharacterDefaultAbility.abilityName, 
            posibleFacesNormalAttack, defaultCharacterDefaultAbility.attackHitbox,
            defaultCharacterDefaultAbility.baseDamage, defaultCharacterDefaultAbility.tilesAffected);
        damageAbilitiesArray.Add(punch);
        DamageAbility saltSplash = new(defaultCharacterStrongerAbility.abilityName,
            posibleFacesStrongAttack, defaultCharacterStrongerAbility.attackHitbox,
            defaultCharacterStrongerAbility.baseDamage, defaultCharacterStrongerAbility.tilesAffected);
        damageAbilitiesArray.Add(saltSplash);
    }
    private void Awake()
    {
      InitializeDefaultCharacter();
      previewManager = FindAnyObjectByType<PreviewManager>();
    }
    public void CalculatePreviewDamageAbilities(int luckyNumber, Vector3 playerPosition, Vector3 lookingDirection)
    {
        luckyNumber++;
        if (luckyNumber > numberOfFaces){
            luckyNumber = 1;
        }
        foreach(var ability in damageAbilitiesArray)
        {
            if (ability == null)
            {
                Debug.Log("Es nulo");
            }
            else
            {
                int[] Cara = ability.Face;
                if (ability.Face.Contains(luckyNumber))
                {
                    int realDamage = ability.damage;
                    foreach (BaseDamageAbility.TileAffected tile in ability.tilesAffected)
                    {
                        float x = tile.coordX * lookingDirection.x - tile.coordY * lookingDirection.y;
                        float y = tile.coordX * lookingDirection.y - tile.coordY * lookingDirection.x;
                        BaseDamageAbility.TileAffected auxTile = new BaseDamageAbility.TileAffected();
                        auxTile.coordX = x + playerPosition.x;
                        auxTile.coordY = y + playerPosition.y;
                        auxTile.coordZ = 0;
                        auxTile.damagePoint = tile.damagePoint;
                        previewManager.RegisterTile(auxTile, PreviewManager.TypeTile.PlayerAttack);
                    }
                }
            }
        }
        previewManager.PreviewTiles();
    }
    public IEnumerator ExecuteAbilities(int luckyNumber,Vector3 playerPosition, Vector3 lookingDirection)
    {
        foreach (var ability in damageAbilitiesArray)
        {
            if (ability == null) { 
                Debug.Log("Es nulo");
            }
            else { 
                int[] Cara = ability.Face;
                if (ability.Face.Contains(luckyNumber))
                {
                    int realDamage = ability.damage;
                    ExecuteDamageAbility(ability, playerPosition, lookingDirection, realDamage);
                    yield return new WaitForSeconds(timeBetweenAbilities);
                }
            }
        }
    }

    public void ExecuteDamageAbility(DamageAbility ability, Vector3 playerPosition, Vector3 attackDirection, int damage)
    {
        
        Transform parent = Instantiate(emptyParent, playerPosition, Quaternion.identity).transform;
        foreach (BaseDamageAbility.TileAffected tile in ability.tilesAffected)
        {
            Vector3 nuevaPosicion = new Vector3(playerPosition.x + tile.coordX, playerPosition.y + tile.coordY, playerPosition.z);
            GameObject attack = Instantiate(ability.attackHitbox, nuevaPosicion, Quaternion.identity, parent);
            attack.GetComponent<AttackHitbox>().Damage = tile.damagePoint;
        }     
        Vector3 rotationVector = new Vector3(0, 0, attackDirection.y * (90) + (90 + attackDirection.x * (-90))*Mathf.Abs(attackDirection.x));
        parent.Rotate(rotationVector);

    }


}
