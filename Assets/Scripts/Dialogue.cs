using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;

public class Dialogue : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is creted

    public TextMeshProUGUI textComponent;
    public TextMeshProUGUI nameComponent;
    public AudioSource blipmaker;
    public Image portrait;

    public DialogueTrigger trigger;
    public PlayerMovement movement;

    public string[] lines;
    public string[] names;
    public Sprite[] icons;
    public AudioResource[] blips;
    public float textSpeed;

    private int index;
    void Start()
    {
        gameObject.SetActive(false);
       
    }
    public void StartFromEvent(){
        startDialogue();
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.E)){
            if(textComponent.text == lines[index]){
                NextLine();
            } else {
                StopAllCoroutines();
                textComponent.text = lines[index];
            }
        }
    }
    void startDialogue(){
        gameObject.SetActive(true);
        //freeze the Player
        movement.Freeze = true;
        index = 0;
        textComponent.text = string.Empty;
        nameComponent.text = names[index];
        portrait.sprite = icons[index];
        blipmaker.resource = blips[index];
        StartCoroutine(TypeLine());
    }
    void NextLine(){
        if(index < lines.Length - 1){
            index++;
            textComponent.text = string.Empty;
            nameComponent.text = names[index];
            portrait.sprite = icons[index];
            blipmaker.resource = blips[index];
            StartCoroutine(TypeLine());
        } else {
            trigger.IsDialogueDone = true;
            trigger.finish = true;
            movement.Freeze = false;
            gameObject.SetActive(false);
        }
    }

    IEnumerator TypeLine(){
        foreach (char c in lines[index].ToCharArray()){
            textComponent.text += c;
            blipmaker.Play();
            yield return new WaitForSeconds(textSpeed);
        }
    }
}
