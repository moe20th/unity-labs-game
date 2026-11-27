using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textDisplay;
    private string[] dialogueSentences;
    private int index = 0;
    public float typingSpeed;
    public GameObject continueButton;
    public GameObject dialogueBox;
    public Rigidbody2D playerRB;


    // Start is called before the first frame update
    void Start()
    {
        dialogueBox.SetActive(false);
        continueButton.SetActive(false);
    }

    public void SetSentences(string[] sentences){
        this.dialogueSentences = sentences;
    }

    public IEnumerator TypeDialogue(){
        dialogueBox.SetActive(true);
        // playerRB.constraints = RigidbodyConstraints2D.FreezePositionX |  RigidbodyConstraints2D.FreezePositionY;
        
        FindObjectOfType<PlayerController>().enabled = false; //instead of freezing
        FindObjectOfType<FollowerEnemy>().enabled = false; //freeze the saw


        foreach (char letter in dialogueSentences[index].ToCharArray()){
            textDisplay.text += letter;
            yield return new WaitForSeconds(typingSpeed);
            if(textDisplay.text == dialogueSentences[index]){
                continueButton.SetActive(true);
            }
        }




    }

    public void NextSentence(){
        Debug.Log("Inside Next Sentence");
        continueButton.SetActive(false);
        if(index < dialogueSentences.Length - 1){
            index++;
            textDisplay.text ="";
            StartCoroutine(TypeDialogue());
        }
        else{
            textDisplay.text = "";
            dialogueBox.SetActive(false);
            this.dialogueSentences = null;
            index = 0;
            // playerRB.constraints = RigidbodyConstraints2D.None; //1. unfreeze
            // playerRB.constraints = RigidbodyConstraints2D.FreezeRotation; //2. freeze z axis again

            FindObjectOfType<PlayerController>().enabled = true; //instead of defreezing (steps 1 & 2) 
            FindObjectOfType<FollowerEnemy>().enabled = true;    //unfreeeze the saw

        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
