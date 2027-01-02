using UnityEngine;

public class NazarEye : Amulet
{
    private int enemyDeathsCount = 0;
    private bool isShieldActive = false;
    private NazarEyeData eyeData;
    public override string Info => $"Defeat {eyeData.EnemyDeathsBetweenActivation} enemies to create a shield that mitigates {Stacks * eyeData.DamageMitigationPerStack} point of damage. \n" +
        $"{eyeData.EnemyDeathsBetweenActivation - enemyDeathsCount} enemies left.";

    public NazarEye(NazarEyeData data) : base(data)
    {
        eyeData = data;
        GameManager.Instance.enemiesManager.OnEnemyDeath += ManageEnemyDeathCount;
        CharacterAbilityManager.onShieldBreak += OnShieldBreak;
    }

    public override void Lose()
    {
        base.Lose();
    }

    public override void Unequip()
    {
        base.Unequip();

        GameManager.Instance.enemiesManager.OnEnemyDeath -= ManageEnemyDeathCount;
        CharacterAbilityManager.onShieldBreak -= OnShieldBreak;
    }

    private void ManageEnemyDeathCount()
    {
        if (!isShieldActive)
        {
            enemyDeathsCount++;
            Debug.Log($"Nazar Eye Enemy Death Count: {enemyDeathsCount}");
        }

        if (enemyDeathsCount >= eyeData.EnemyDeathsBetweenActivation && !isShieldActive) // When the deaths counter reaches the objective and there are no shilds active yet, create a shield.
        {
            GameManager.Instance.characterAbilityManager.ShieldEquiped = Stacks * eyeData.DamageMitigationPerStack;
            Debug.Log("Calling to create a shield");

            isShieldActive = true;
            enemyDeathsCount = 0;
        }

        UpdateInfo();
    }

    public override void Hurry()
    {
        if (isShieldActive) { return; }

        enemyDeathsCount = eyeData.EnemyDeathsBetweenActivation - 1;
        UpdateInfo();
    }

    private void OnShieldBreak() 
    {
        isShieldActive = false;
    }

}