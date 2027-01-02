using UnityEngine;

// Lo que sale en el glosario, en el orden en que se lista
[CreateAssetMenu(menuName = "UI/Glosario")]
public class GlossaryData : ScriptableObject
{
    public BaseDamageAbility[] attacks;
    public Enemy[] enemies;
    public AmuletData[] charms;
    public CurseData[] curses;
}
