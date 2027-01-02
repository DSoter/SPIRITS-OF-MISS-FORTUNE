using UnityEngine;

// Como los datos de un amuleto, pero de algo que ocurre cada cierto número de turnos
public abstract class CurseData : AmuletData
{
    [Space(5)]

    [Header("Curse")]
    [Tooltip("Cada cuántos turnos aparece el aviso. El efecto llega en el turno siguiente.")]
    [SerializeField, Min(2)] private int turns = 13;
    public int Turns => turns;
}
