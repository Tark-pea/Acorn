using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using TMPro;

public class PlayerManager : MonoBehaviour
{
    // Pain
    public GameObject hurt1;
    public GameObject hurt2;
    public GameObject hurt3;
    
    public GameObject preachButton;
    public GameObject waterButton;
    public GameObject followerAdditionLbl;

    public GameObject DialogBox;
    public TextMeshProUGUI characterNameLbl; 
    public TextMeshProUGUI dialogTextLbl; 
    
    public float hurtCount;
    
    private PlayerMovement playerMovement;
    
    public int water = 0;
    public int maxWater = 3;
    public List<CharacterVals> followerList = new List<CharacterVals>();
    public float drinkInterval = 20f;
    float drinkTimer;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetHurt();
        preachButton.SetActive(false);
        waterButton.SetActive(false);
        followerAdditionLbl.SetActive(false);
        DialogBox.SetActive(false);
        
        playerMovement = GetComponent<PlayerMovement>();
    }

    // Update is called once per frame
    void Update()
    {
        if (hurtCount > 20)
        {
            hurt3.SetActive(true);
            Color hurtColor = hurt3.gameObject.GetComponent<Image>().color;
            hurt3.gameObject.GetComponent<Image>().color = new Color(hurtColor.r, hurtColor.g, hurtColor.b, hurtColor.a + (Time.deltaTime / 10));
            playerMovement.walkingSpeed = 100;
        }
        if (hurtCount > 15)
        {
            hurt2.SetActive(true);
        }
        if (hurtCount > 10)
        {
            hurt1.SetActive(true);
        }
    }

    public void OnTriggerStay2D(Collider2D other)
    {
        
        if (other.gameObject.CompareTag("InPain"))
        {
            var man = other.GetComponentInParent<HurtMan>();
            if (man != null && man.freed) return;

            hurtCount += Time.deltaTime;

            if (man != null && Input.GetKey(KeyCode.E))
            {
                int helpers = followerList.Count(f => f.role == CharacterVals.Role.Carrier);
                man.liftProgress += Time.deltaTime * (1 + helpers);
                if (man.liftProgress >= man.liftNeeded) FreeMan(man);
            }
        }

        if (other.CompareTag("npc"))
        {
            var c = other.GetComponent<CharacterVals>();
            if (c.state != CharacterVals.State.Follower && !DialogBox.activeSelf)
            {
                preachButton.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E)) Interact(c);
            }
        }

        if (other.gameObject.CompareTag("water"))
        {
            waterButton.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                GetWater();
            }
        }
    }
    
    public void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("InPain"))
        {
            ResetHurt();
            playerMovement.walkingSpeed = 200;
        }

        if (other.gameObject.CompareTag("npc"))
        {
            preachButton.gameObject.SetActive(false);
        }
    }
    
    void FreeMan(HurtMan man)
    {
        man.freed = true;
        man.painZone.enabled = false;
        ResetHurt();
        playerMovement.walkingSpeed = 200;
        if (man.asFollower != null) Convert(man.asFollower);
    }

    public void GetWater()
    {
        if (water < maxWater) { water++; }
    }

    void Interact(CharacterVals c)
    {
        preachButton.SetActive(false);
        if (c.state == CharacterVals.State.Unmet)
        {
            if ((new System.Random()).Next(1, 10) < 2) { Convert(c); return; }
            c.state = CharacterVals.State.Asked;
            StartCoroutine(DialogSequence(c));
        }
        else if (c.state == CharacterVals.State.Asked)
        {
            if (water > 0) GiveWater(c);
            else StartCoroutine(Say(c.displayName, "Still no water? Come back when you have some."));
        }
    }

    void Convert(CharacterVals c)
    {
        c.state = CharacterVals.State.Follower;
        c.transform.GetChild(1).gameObject.SetActive(true);
        StartCoroutine(AddFollower(c));
    }

    IEnumerator Say(string who, string line, float t = 4f)
    {
        DialogBox.SetActive(true);
        characterNameLbl.text = who;
        dialogTextLbl.text = line;
        yield return new WaitForSeconds(t);
        DialogBox.SetActive(false);
    }
    
    public void ResetHurt()
    {
        hurtCount = 0;
        hurt1.SetActive(false);
        hurt2.SetActive(false);
        hurt3.SetActive(false);
        hurt3.gameObject.GetComponent<Image>().color = new Color(0, 0, 0, 0);

    }

    IEnumerator AddFollower(CharacterVals charVal)
    {
        followerList.Add(charVal);
        followerAdditionLbl.SetActive(true);
        yield return new WaitForSeconds(4);
        followerAdditionLbl.SetActive(false);
    }

    IEnumerator DialogSequence(CharacterVals c)
    {
        DialogBox.SetActive(true);
        characterNameLbl.text = c.displayName;
        var lines = c.GetDialogText();
        foreach (var l in lines)
        {
            dialogTextLbl.text = l;
            yield return new WaitForSeconds(5);
        }
        DialogBox.SetActive(false);
    }

    public void GiveWater(CharacterVals c)
    {
        water--;
        c.trust++;
        if (c.trust >= c.trustNeeded) Convert(c);
        else StartCoroutine(Say(c.displayName, "Thanks. " + (c.trustNeeded - c.trust) + " more and I'm with you."));
    }
    
}