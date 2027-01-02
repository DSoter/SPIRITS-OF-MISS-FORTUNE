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

    // Max Health
    [SerializeField] int maxHealth;
    public int MaxHealth
    {
        get { return maxHealth; }
    }

    // Health
    [SerializeField] private int actualHealth;
    public int ActualHealth
    {
        get { return actualHealth; }
    }

    // Karma (money)
    private int karma;

    public int Karma
    {
        get { return karma; }
    }

    private List<Modifier> karmaAddModifiers = new();
    private List<Modifier> karmaMultModifiers = new();

    // Events
    public static event Action<int> onHealthModified;
    public static event Action<int> onMaxHealthModified;
    public static event Action<int> onKarmaModified;
    public static event Action onShieldBreak;
    public event Action AttacksModified;

    // Script References
    private PreviewManager previewManager;
    private MovingPlayer movingPlayer;
    private List<DamageAbility> damageAbilitiesArray = new List<DamageAbility>();

    [SerializeField] GameObject emptyParent;

    // Timings
    [SerializeField] float secondsBetweenAbilities;

    // Default Attacks
    [SerializeField] BaseDamageAbility defaultCharacterDefaultAbility;

    // Attack Limit
    [Tooltip("Maximum number of attacks assigned to the same number.")]
    [SerializeField, Min(1)] private int maxAttacksPerFace = 4;
    public int MaxAttacksPerFace
    {
        get { return maxAttacksPerFace; }
    }

    // Shield Management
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
                if(shieldReference != null)
                {
                    onShieldBreak?.Invoke();
                    Destroy(shieldReference);
                }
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

    // Testing
    [Header("Testing")]
    [Tooltip("Karma the player will have after using the context menu option \"Testing/Set Karma\".")]
    [SerializeField, Min(0)] private int testingKarma = 100;

    private void Awake()
    {
        actualHealth = maxHealth;
        previewManager = FindAnyObjectByType<PreviewManager>();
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
    public void AddKarma(int karmaAmount)
    {
        float aux = karmaAmount;

        foreach(Modifier mod in karmaAddModifiers)                                              // Apply first all the aditive modificators
        {
            aux = mod.Apply(aux);
        }

        foreach(Modifier mod in karmaMultModifiers)                                             // Apply then all the multiplicative modificators
        {
            aux = mod.Apply(aux);
        }


        Debug.Log($"CharacterManager adds: {(int) MathF.Ceiling(aux)} karma");

        if (aux <= 1)                                                                            // If the added karma results on less than one, add one instead of cero.
        {
            karma += 1;
        }
        else
        {
            karma += (int) MathF.Ceiling(aux);
        }

        onKarmaModified?.Invoke(karma);
    }

    public void RemoveKarma(int amount)
    {
        karma -= amount;
        onKarmaModified?.Invoke(karma);
    }

    [ContextMenu("Testing/Set Karma")]
    void SetTestingKarma()
    {
        karma = testingKarma;                                                                   // Set the exact amount, ignoring the karma modifiers

        onKarmaModified?.Invoke(karma);
    }

    public void Reset()
    {
        damageAbilitiesArray.Clear();
        InitializeDefaultCharacter();
        ShieldEquiped = 0;
        karma = 0;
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

        damageAbilitiesArray.Add(new DamageAbility(defaultCharacterDefaultAbility, posibleFacesNormalAttack));
        Discovery.AddAttack(defaultCharacterDefaultAbility);
        AttacksModified?.Invoke();
    }

    public IEnumerable<DamageAbility> GetAttacksForFace(int face)
    {
        return damageAbilitiesArray.Where(ability => ability.Face.Contains(face));
    }

    public bool HasRoomForAttack(int face)
    {
        return GetAttacksForFace(face).Count() < maxAttacksPerFace;
    }

    public List<int> GetFacesWithRoom()
    {
        return Enumerable.Range(1, numberOfFaces).Where(HasRoomForAttack).ToList();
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
        StartCoroutine(previewManager.TimerPreviewTiles());
    }
    public IEnumerator ExecuteAbilities(int luckyNumber, Vector3 playerPosition, Vector3 lookingDirection)
    {
        // Iterate over a copy: an attack can be added while these are being executed
        foreach (DamageAbility ability in GetAttacksForFace(luckyNumber).ToList())
        {
            AudioManager.Instance.PlaySound("player_attack");

            ExecuteDamageAbility(ability, playerPosition, lookingDirection, ability.damage);
            Debug.Log($"Habiliad {ability.AbilityName} lanzada");
            yield return new WaitForSeconds(secondsBetweenAbilities);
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
            attack.GetComponent<AttackHitbox>().LifeDuration = secondsBetweenAbilities;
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
            attack.GetComponent<AttackHitbox>().LifeDuration = secondsBetweenAbilities;
        }
        Instantiate(ability.attackAnimation, Vector3.right, Quaternion.identity, parent);
        Vector3 rotationVector = new Vector3(0, 0, attackDirection.y * (90) + (90 + attackDirection.x * (-90)) * Mathf.Abs(attackDirection.x));
        parent.Rotate(rotationVector);

    }
    public void AddAttack(BaseDamageAbility ability, int face)
    {
        if (!HasRoomForAttack(face))
        {
            Debug.LogWarning($"{ability.abilityName} was not added: the number {face} already has {maxAttacksPerFace} attacks");
            return;
        }

        int[] faces = { face };

        damageAbilitiesArray.Add(new DamageAbility(ability, faces));
        Discovery.AddAttack(ability);
        AttacksModified?.Invoke();
    }

    public void TakeDamage(int damage)
    {
        if (GameManager.Instance.IsInTransition) { return; }

        AudioManager.Instance.PlaySound("hurt");

        if(ShieldEquiped > 0)
        {
            damage = Math.Max(0, damage - ShieldEquiped);       // Mitigate damage
            ShieldEquiped = 0;                                  // Lose shield
        }
        actualHealth = Math.Max(actualHealth - damage, 0);

        onHealthModified?.Invoke(actualHealth);

        if (actualHealth <=0)
        {
            if (movingPlayer == null)
            {
                movingPlayer = FindAnyObjectByType<MovingPlayer>();
            }
            GameManager.Instance.BeginTransition();
            SceneManager.LoadSceneAsync(SceneNames.GameOver);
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
        actualHealth = Math.Min(actualHealth, maxHealth);

        onMaxHealthModified?.Invoke(maxHealth);
    }

    // MANAGEMENT OF THE KARMA GAINING MODIFIERS
    public Modifier AddKarmaModifier(ModifierType type, float amount)
    {
        Modifier mod = new Modifier(type, amount);

        if(type == ModifierType.Add)
        {
            karmaAddModifiers.Add(mod);
        }
        else if(type == ModifierType.Mult)
        {
            karmaMultModifiers.Add(mod);
        }

        return mod;
    }

    public void RemoveKarmaModifier(Modifier modifier)
    {
        if (modifier.Type == ModifierType.Add)
        {
            karmaAddModifiers.Remove(modifier);
        }
        else if (modifier.Type == ModifierType.Mult)
        {
            karmaMultModifiers.Remove(modifier);
        }
    }
}
