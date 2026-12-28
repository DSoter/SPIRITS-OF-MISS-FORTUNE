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

    private void Awake()
    {
        attackBarOpener.enabled = false; // La barra de ataques no se puede abrir mientras el contador esta oculto
    }

    public void StartDialog() 
    {
        Debug.Log("Starting Dialog");
        StartCoroutine(DialogCoroutine());
    }

    public IEnumerator DialogCoroutine()
    {
        dialogBox.transform.parent.gameObject.SetActive(true);

        int i = 0;

        foreach (DialogFrase dialog in dialogInfo.dialogFrases)
        {
            // Check for especial events
            switch (i)
            {
                case 8:
                    HUD_Relic.color = new Color(1,1,1,1); // Hacer visible icono de contador
                    attackBarOpener.enabled = true;
                    HUD_Counter.alpha = 1; // Hacer visible numero de contador
                    break;
                case 12:
                    GameManager.Instance.characterAbilityManager.InitializeDefaultCharacter();
                    break;
            }

            AudioManager.Instance.PlaySound("fortune");
            dialogBox.text = dialog.frase;

            yield return new WaitForSeconds(dialog.waitingSecs);

            i++;
        }

        dialogBox.transform.parent.gameObject.SetActive(false);
        blockStairs.SetActive(false);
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
