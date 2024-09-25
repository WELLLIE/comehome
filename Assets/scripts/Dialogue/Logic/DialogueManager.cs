using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{
    public GameObject dialoguePanel1;
    public Text dialogueText;
    public Text speaker;

    private BoxCollider2D mycollider;

    private Queue<string> sentences;
    private Queue<string> sentences2;//

    private void Start()
    {
        sentences = new Queue<string>();
        sentences2 = new Queue<string>();//

        dialoguePanel1.SetActive(false);
        mycollider = GetComponent<BoxCollider2D>();
        mycollider.enabled = false;
    }
    public void StartDialogue(string[] dialogueSentences, string[] name)//
    {
        mycollider.enabled = true;
        dialoguePanel1.SetActive(true);
        sentences.Clear();

        foreach(string sentence in dialogueSentences)
        {
            sentences.Enqueue(sentence);
        }

        foreach (string sentence2 in name)//
        {
            sentences2.Enqueue(sentence2);
        }

        OnstartAction();
        DisplayNextSentence();
        EventHandler.CallTalkingEvent(TalkingState.isTalking);
    }

     public void DisplayNextSentence()
    {
        if(sentences.Count == 0)
        {
            EndDialogue();
            return;
        }
        string sentence = sentences.Dequeue();
        string name = sentences2.Dequeue();//

        dialogueText.text = sentence;
        speaker.text = name;//
    }

    void EndDialogue()
    {       
        mycollider.enabled = false;
        dialoguePanel1.SetActive(false);
        OnEndAction();
        EventHandler.CallTalkingEvent(TalkingState.noTalking);
    }
    public virtual void OnstartAction()
    {

    }
    public virtual void OnEndAction()
    {

    }
    //dialogue的碰撞体直接为全屏
}
