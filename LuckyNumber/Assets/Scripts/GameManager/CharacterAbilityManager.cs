using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CharacterAbilityManager : MonoBehaviour
{
    [SerializeField] int numberOfFaces;
    [SerializeField] int maxHealth;

    public int MaxHealth
    {
        get { return maxHealth; }
    }
    [SerializeField] private int actualHealth;

    public int ActualHealth
    {
        get { return actualHealth; }
    }

    private int numberOfCoins;

    public int NumberOfCoins
    {
        get { return numberOfCoins; }
    }

    // Health Events

    public static event Action<int> onHealthModified;
    public static event Action<int> onMaxHealthModified;
    public static event Action<int> onMoneyModified;

    private PreviewManager previewManager;
    private MovingPlayer movingPlayer;
    private List<DamageAbility> damageAbilitiesArray = new List<DamageAbility>();

    [SerializeField] GameObject emptyParent;

    [SerializeField] float timeBetweenAbilities;

    [SerializeField] BaseDamageAbility defaultCharacterDefaultAbility;
    [SerializeField] BaseDamageAbility defaultCharacterStrongerAbility;

    [SerializeField] GameObject shieldPrefab;
    private GameObject shieldReference;
    private int shieldEquiped;
    public int ShieldEquiped { 
        get {  return shieldEquiped; } 
        set 
        {
            shieldEquiped = value;
            if (value <= 0)
            {
                shieldReference = null;
            }
            else
            {
                if(shieldReference == null)
                {
                    if (movingPlayer == null)
                    {
                        movingPlayer = FindAnyObjectByType<MovingPlayer>();
                    }
                    shieldReference = Instantiate(shieldPrefab, movingPlayer.transform);
                }
            }
        } 
    }
    public void AddCoins(int coinsObtained)
    {
        numberOfCoins += coinsObtained;
        onMoneyModified?.Invoke(coinsObtained);
    }
    public void RefreshShield()
    {
        if (shieldEquiped > 0 && shieldReference == null)
        {
            if (movingPlayer == null)
            {
                movingPlayer = FindAnyObjectByType<MovingPlayer>();
            }
            shieldReference = Instantiate(shieldPrefab, movingPlayer.transform);
        }
    }
    public void ClearAttacks()
    {
        damageAbilitiesArray.Clear();
        InitializeDefaultCharacter();
    }
    public int GetNumberOfFaces()
    {
        return numberOfFaces;
    }

    [ContextMenu("Initialize Attacks")]
    public void InitializeDefaultCharacter()
    {
        numberOfFaces = 6;
        maxHealth = 3;
        actualHealth = 3;
        int[] posibleFacesNormalAttack = { 2, 4, 6 };
        //int[] posibleFacesStrongAttack = { 6 };

        DamageAbility punch = new(defaultCharacterDefaultAbility.abilityName,
            posibleFacesNormalAttack, defaultCharacterDefaultAbility.attackHitbox,
            defaultCharacterDefaultAbility.baseDamage, defaultCharacterDefaultAbility.tilesAffected, defaultCharacterDefaultAbility.attackAnimation, defaultCharacterDefaultAbility.attackDuration);

        damageAbilitiesArray.Add(punch);

        //DamageAbility saltSplash = new(defaultCharacterStrongerAbility.abilityName,
        //    posibleFacesStrongAttack, defaultCharacterStrongerAbility.attackHitbox,
        //    defaultCharacterStrongerAbility.baseDamage, defaultCharacterStrongerAbility.tilesAffected, defaultCharacterStrongerAbility.attackAnimation, defaultCharacterStrongerAbility.attackDuration);

        //damageAbilitiesArray.Add(saltSplash);
    }
    private void Awake()
    {
        //InitializeDefaultCharacter(); //-> ACTIVAR CON CONVERSACIÓN CON DIOSA FORTUNA
        actualHealth = maxHealth;
        previewManager = FindAnyObjectByType<PreviewManager>();
    }
    public void CalculatePreviewDamageAbilities(int luckyNumber, Vector3 playerPosition, Vector3 lookingDirection)
    {
        luckyNumber++;
        if (luckyNumber > numberOfFaces)
        {
            luckyNumber = 1;
        }
        foreach (var ability in damageAbilitiesArray)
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
    public IEnumerator ExecuteAbilities(int luckyNumber, Vector3 playerPosition, Vector3 lookingDirection)
    {
        foreach (var ability in damageAbilitiesArray)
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
                    AudioManager.Instance.PlaySound("player_attack");

                    int realDamage = ability.damage;
                    ExecuteDamageAbility(ability, playerPosition, lookingDirection, realDamage);
                    Debug.Log($"Habiliad {ability.AbilityName} lanzada");
                    yield return new WaitForSeconds(timeBetweenAbilities);
                }
            }
        }
    }

    public void ExecuteDamageAbility(DamageAbility ability, Vector3 playerPosition, Vector3 attackDirection, int damage)
    {
        if (ability.attackAnimation == null)
        {
            ExecuteDamageAbilityWithoutRotation(ability, playerPosition, attackDirection, damage);
        }
        else
        {
            ExecuteDamageAbilityWithRotation(ability, playerPosition, attackDirection, damage);
        }
    }

    public void ExecuteDamageAbilityWithoutRotation(DamageAbility ability, Vector3 playerPosition, Vector3 attackDirection, int damage)
    {
        Debug.Log(attackDirection);
        Transform parent = Instantiate(emptyParent, playerPosition, Quaternion.identity).transform;
        foreach (BaseDamageAbility.TileAffected tile in ability.tilesAffected)
        {
            float x = tile.coordX * attackDirection.x - tile.coordY * attackDirection.y;
            float y = tile.coordX * attackDirection.y - tile.coordY * attackDirection.x;
            Vector3 attackPosition = new Vector3(x + playerPosition.x, y + playerPosition.y, 0);
            GameObject attack = Instantiate(ability.attackHitbox, attackPosition, Quaternion.identity, parent);
            attack.GetComponent<AttackHitbox>().Damage = tile.damagePoint;
            attack.GetComponent<AttackHitbox>().LifeDuration = timeBetweenAbilities;
        }

    }
    public void ExecuteDamageAbilityWithRotation(DamageAbility ability, Vector3 playerPosition, Vector3 attackDirection, int damage)
    {
        Debug.Log(attackDirection);
        Transform parent = Instantiate(emptyParent, playerPosition, Quaternion.identity).transform;
        foreach (BaseDamageAbility.TileAffected tile in ability.tilesAffected)
        {
            Vector3 nuevaPosicion = new Vector3(playerPosition.x + tile.coordX, playerPosition.y + tile.coordY, playerPosition.z);
            GameObject attack = Instantiate(ability.attackHitbox, nuevaPosicion, Quaternion.identity, parent);
            attack.GetComponent<AttackHitbox>().Damage = tile.damagePoint;
            attack.GetComponent<AttackHitbox>().LifeDuration = timeBetweenAbilities;
        }
        Instantiate(ability.attackAnimation, Vector3.right, Quaternion.identity, parent);
        Vector3 rotationVector = new Vector3(0, 0, attackDirection.y * (90) + (90 + attackDirection.x * (-90)) * Mathf.Abs(attackDirection.x));
        parent.Rotate(rotationVector);

    }
    public void AddAttack(BaseDamageAbility ability, int face)
    {
        int[] faces = { face };

        DamageAbility newAtk = new(ability.abilityName,
            faces, ability.attackHitbox,
            ability.baseDamage, ability.tilesAffected, ability.attackAnimation, ability.attackDuration);

        damageAbilitiesArray.Add(newAtk);
    }

    public void TakeDamage(int damage)
    {
        AudioManager.Instance.PlaySound("hurt");

        if(shieldEquiped > 0) {
            int auxShield = ShieldEquiped;
            ShieldEquiped -= damage;
            if(damage > auxShield)
            {
                damage -= auxShield;
            }
            else
            {
                damage = 0;
            }
        }
        actualHealth = Math.Max(actualHealth - damage, 0);

        onHealthModified?.Invoke(actualHealth);

        if (actualHealth <=0)
        {
            if (movingPlayer == null)
            {
                movingPlayer = FindAnyObjectByType<MovingPlayer>();
            }
            //Destroy(movingPlayer.gameObject);
            SceneManager.LoadSceneAsync(8);
        }
    }

    [ContextMenu("Testing/Heal")]
    void HealOne()
    {
        Heal(1);
    }

    public void Heal(int amount)
    {
        actualHealth = Math.Min(actualHealth + amount, maxHealth);

        onHealthModified?.Invoke(actualHealth);
    }

    [ContextMenu("Testing/Add Max Health")]
    void AddOneHeart()
    {
        AddMaxHealth(1);
    }

    public void AddMaxHealth(int amount) 
    {
        maxHealth += amount;
        actualHealth += amount;

        Debug.Log($"New Max Health: {maxHealth}");

        onMaxHealthModified?.Invoke(maxHealth);
    }

    public void DecreaseMaxHealth(int amount)
    {
        maxHealth -= amount;

        onMaxHealthModified?.Invoke(maxHealth);
    }
}
