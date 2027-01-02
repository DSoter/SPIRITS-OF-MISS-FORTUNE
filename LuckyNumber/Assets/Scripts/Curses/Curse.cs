using System.Collections;

// Un amuleto malo: cada X turnos avisa con casillas moradas y en el turno siguiente ocurre
public abstract class Curse : Amulet
{
    private readonly CurseData curseData;
    private int turn;
    private bool isPrepared;

    private int TurnsLeft => isPrepared ? 0 : curseData.Turns - turn % curseData.Turns;

    public override int Counter => TurnsLeft;
    public override string Info => isPrepared ? "It is happening. Watch the purple tiles!" : $"{Warning} in {TurnsLeft} turns.";

    // Cómo empieza la frase que dice lo que falta
    protected abstract string Warning { get; }

    protected Curse(CurseData data) : base(data)
    {
        curseData = data;
    }

    public IEnumerator PassTurn(CurseManager manager)
    {
        turn++;

        if (isPrepared)
        {
            isPrepared = false;
            yield return Strike(manager);
            if (GameManager.Instance.IsInTransition) { yield break; }    // El golpe ha matado al jugador
        }

        if (turn % curseData.Turns == 0) { isPrepared = Prepare(manager); }
        UpdateInfo();
    }

    // Las casillas marcadas dejan de servir, por ejemplo al cambiar de piso
    public override void CancelPrepared()
    {
        isPrepared = false;
        UpdateInfo();
    }

    // Para probarla sin esperar: avisa en el próximo turno
    public override void Hurry()
    {
        if (isPrepared) { return; }

        turn = curseData.Turns - 1;
        UpdateInfo();
    }

    // Marca las casillas. Devuelve false si esta vez no puede ocurrir
    protected abstract bool Prepare(CurseManager manager);
    protected abstract IEnumerator Strike(CurseManager manager);
}
