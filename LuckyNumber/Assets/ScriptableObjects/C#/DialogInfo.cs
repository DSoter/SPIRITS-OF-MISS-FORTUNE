using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "DialogInfo", menuName = "Scriptable Objects/DialogInfo")]
public class DialogInfo : ScriptableObject
{
    public List<DialogFrase> dialogFrases = new List<DialogFrase>();

    [Serializable]
    public struct DialogFrase
    {
        [TextArea]
        public string frase;
        public float waitingSecs;
    }
}
