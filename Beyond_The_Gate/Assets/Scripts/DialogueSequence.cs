using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string speakerName = "Dr. Elizabeth";
    [TextArea(2, 5)]
    public string subtitleText;
}

[CreateAssetMenu(fileName = "NewRadioDialogue", menuName = "Dialogue/Radio Sequence")]
public class DialogueSequence : ScriptableObject
{
    public DialogueLine[] lines;
}