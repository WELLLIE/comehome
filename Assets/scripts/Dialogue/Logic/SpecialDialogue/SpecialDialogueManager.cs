using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SpecialDialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel1;
    public Text dialogueText;
    //public Button nextButton;
    private BoxCollider2D mycollider;

    private Queue<string> sentences;

    private void Start()
    {
        sentences = new Queue<string>();
        //nextButton.onClick.AddListener(DisplayNextSentence);
        dialoguePanel1.SetActive(false);
        mycollider = GetComponent<BoxCollider2D>();
        mycollider.enabled = false;
    }
    public void StartDialogue(string[] dialogueSentences)
    {
        mycollider.enabled = true;
        dialoguePanel1.SetActive(true);
        sentences.Clear();

        foreach (string sentence in dialogueSentences)
        {
            sentences.Enqueue(sentence);
        }
        OnstartAction();

        DisplayNextSentence();
        //EventHandler.CallGameStateChangeEvent(GameState.Pause);
    }

    public void DisplayNextSentence()
    {
        if (sentences.Count == 0)
        {
            EndDialogue();
            return;
        }
        string sentence = sentences.Dequeue();
        dialogueText.text = sentence;
    }

    void EndDialogue()
    {
        mycollider.enabled = false;
        dialoguePanel1.SetActive(false);
        OnEndAction();
        //EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
    }

    public virtual void OnEndAction()
    {

    }
    public virtual void OnstartAction()
    {

    }
    //让dialogue的碰撞体直接为全屏如何
}
