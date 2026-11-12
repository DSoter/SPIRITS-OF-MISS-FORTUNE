using System.Collections;
using TMPro;
using UnityEngine;

public class DialogTrigger : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI dialogBox;
    [SerializeField] private DialogInfo dialogInfo;

    public void StartDialog() 
    {
        StartCoroutine(DialogCoroutine());
    }

    public IEnumerator DialogCoroutine()
    {
        return null;
        // COMPLETAR: Block Player Movement

        //foreach (string frase in dialogInfo.dialogFrases) 
        //{ 
        //    dialogBox.text = frase;

        //    yield return new WaitForSeconds(2);
        //}
    }
}
