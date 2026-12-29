using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static DialogInfo;

public class DialogTrigger : MonoBehaviour
{
    private bool isFirstTime = true;

    [SerializeField] private TextMeshProUGUI dialogBox;
    [SerializeField] private DialogInfo dialogInfo;

    [SerializeField] private GameObject blockStairs;
    [SerializeField] private Image HUD_Relic;
    [SerializeField] private TextMeshProUGUI HUD_Counter;
    [SerializeField] private AttackBarOpener attackBarOpener;
    [Tooltip("Appears with the second line and skips the rest of the dialog.")]
    [SerializeField] private Button skipButton;

    private Coroutine dialogRoutine;
    private bool areAttacksGiven;

    private void Awake()
    {
        attackBarOpener.enabled = false; // La barra de ataques no se puede abrir mientras el contador esta oculto
        skipButton.onClick.AddListener(SkipDialog);
        skipButton.gameObject.SetActive(false);
    }

    public void StartDialog() 
    {
        Debug.Log("Starting Dialog");
        dialogRoutine = StartCoroutine(DialogCoroutine());
    }

    public IEnumerator DialogCoroutine()
    {
        dialogBox.transform.parent.gameObject.SetActive(true);

        int i = 0;

        foreach (DialogFrase dialog in dialogInfo.dialogFrases)
        {
            if (i == 1) { skipButton.gameObject.SetActive(true); }

            // Check for especial events
            switch (i)
            {
                case 8:
                    ShowClock();
                    break;
                case 12:
                    GiveAttacks();
                    break;
            }

            AudioManager.Instance.PlaySound("fortune");
            dialogBox.text = dialog.frase;

            yield return new WaitForSeconds(dialog.waitingSecs);

            i++;
        }

        FinishDialog();
    }

    public void SkipDialog()
    {
        if (dialogRoutine == null) { return; }

        StopCoroutine(dialogRoutine);
        FinishDialog();
    }

    // Leaves the level as after hearing the whole dialog
    private void FinishDialog()
    {
        dialogRoutine = null;
        ShowClock();
        GiveAttacks();

        skipButton.gameObject.SetActive(false);
        dialogBox.transform.parent.gameObject.SetActive(false);
        blockStairs.SetActive(false);
    }

    private void ShowClock()
    {
        HUD_Relic.color = new Color(1,1,1,1); // Hacer visible icono de contador
        attackBarOpener.enabled = true;
        HUD_Counter.alpha = 1; // Hacer visible numero de contador
    }

    private void GiveAttacks()
    {
        if (areAttacksGiven) { return; }

        areAttacksGiven = true;
        GameManager.Instance.characterAbilityManager.InitializeDefaultCharacter();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isFirstTime)
        {
            isFirstTime = false;
            StartDialog();
        }
    }
}
