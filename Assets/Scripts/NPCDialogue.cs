using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCDialogue : MonoBehaviour
{
    public Dialogue dialogueManager;
    void OnTriggerEnter2D(Collider2D other){
        if(other.tag == "Player"){
            string[] dialogue = { "Red Riding Hood: ..Um, hello? What exactly are you?",
                      "Bobby: I'm Bobby! I'm just a guy. Do you know a way outta here?",
                      "Red Riding Hood: Guess so.. OK, um, lead the way." }; //specify the dialogue between characters
        dialogueManager.SetSentences(dialogue);
        dialogueManager.StartCoroutine(dialogueManager.TypeDialogue());
        Destroy(GetComponent<BoxCollider2D>(), 5f);
        }




    }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
