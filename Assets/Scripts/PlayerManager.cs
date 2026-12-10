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
    public GameObject helpButton;
    public GameObject followerAdditionLbl;

    public GameObject DialogBox;
    public TextMeshProUGUI characterNameLbl; 
    public TextMeshProUGUI dialogTextLbl; 
    
    public TextMeshProUGUI waterLbl;
    public TextMeshProUGUI followersLbl;
    
    public float hurtCount;
    
    private PlayerMovement playerMovement;
    
    public int water = 0;
    public int maxWater = 3;
    public List<CharacterVals> followerList = new List<CharacterVals>();
    public float drinkInterval = 20f;
    float drinkTimer;

    public GameObject dogExplosionParticles;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetHurt();
        preachButton.SetActive(false);
        waterButton.SetActive(false);
        followerAdditionLbl.SetActive(false);
        DialogBox.SetActive(false);
        
        playerMovement = GetComponent<PlayerMovement>();

        StartCoroutine(StartSequence());

    }

    // Update is called once per frame
    void Update()
    {
        if (hurtCount > 25)
        {
            hurt3.SetActive(true);
            Color hurtColor = hurt3.GetComponent<Image>().color;
            hurt3.GetComponent<Image>().color = new Color(hurtColor.r, hurtColor.g, hurtColor.b, hurtColor.a + (Time.deltaTime / 10));
        }
        else if (hurtCount > 15)
        {
            hurt2.SetActive(true);
            Color hurtColor = hurt2.transform.GetChild(0).GetComponent<SpriteRenderer>().color;
            hurt2.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color(hurtColor.r, hurtColor.g, hurtColor.b, Math.Min(hurtColor.a + (Time.deltaTime / 10), 235));
            hurt2.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = new Color(hurtColor.r, hurtColor.g, hurtColor.b, Math.Min(hurtColor.a + (Time.deltaTime / 10), 235));
            playerMovement.walkingSpeed = 100;
        }
        else if (hurtCount > 5)
        {
            hurt1.SetActive(true);
            Color hurtColor = hurt1.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color;
            hurt1.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color(hurtColor.r, hurtColor.g, hurtColor.b, Math.Min(hurtColor.a + (Time.deltaTime / 10), 235));
            hurt1.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = new Color(hurtColor.r, hurtColor.g, hurtColor.b, Math.Min(hurtColor.a + (Time.deltaTime / 10), 235));
            
        }
        
        
        // TODO
        drinkTimer += Time.deltaTime;
        if (drinkTimer >= drinkInterval)
        {
            drinkTimer = 0;
            for (int i = followerList.Count - 1; i >= 0; i--)
            {
                if (water > 0) water--;
                else
                {
                    var f = followerList[i];
                    //f.state = CharacterVals.State.Unmet;
                    //f.trust = 0;
                    //f.transform.GetChild(1).gameObject.SetActive(false);
                    //followerList.RemoveAt(i);
                }
            }
        }
        
        waterLbl.text = "Water: " + water + "/" + maxWater;
        followersLbl.text = "Followers: " + followerList.Count;
    }



    public void OnTriggerStay2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("InPain"))
        {
            var man = other.GetComponentInParent<HurtMan>();
            if (man != null && man.freed) return;

            hurtCount += Time.deltaTime;
            helpButton.SetActive(true);
            if (man != null && Input.GetKey(KeyCode.E))
            {
                ImortalSnail immortalSnail = other.GetComponent<ImortalSnail>();
                if (immortalSnail != null)
                {
                    StartCoroutine(DoDog(immortalSnail));
                }
                else
                {
                    int helpers = followerList.Count(f => f.role == CharacterVals.Role.Carrier);
                    man.liftProgress += Time.deltaTime * (1 + helpers);
                    if (man.liftProgress >= man.liftNeeded)
                    {
                        helpButton.SetActive(false);
                        FreeMan(man);
                    }
                }
            }
        }

        if (other.CompareTag("npc")) 
        {
            var c = other.GetComponent<CharacterVals>();
            if (c.state != CharacterVals.State.Follower && !DialogBox.activeSelf)
            {
                preachButton.SetActive(true);
                if (Input.GetKey(KeyCode.E)) Interact(c);
            }
        }
        

        if (other.CompareTag("death"))
        {
            var c = other.GetComponent<Death>();
            
            if (c == null ) return;
            if (!c.played  && !DialogBox.activeSelf)
            {
                foreach (string i in c.playerLines)
                {
                    StartCoroutine(Say("You", i, 5));
                }

                c.played = true;
            }
        }

        if (other.gameObject.CompareTag("water"))
        {
            waterButton.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E) && !DialogBox.activeSelf)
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
            playerMovement.walkingSpeed = 400;
            helpButton.SetActive(false);
        }

        if (other.gameObject.CompareTag("npc"))
        {
            preachButton.gameObject.SetActive(false);
        }
        if (other.gameObject.CompareTag("water"))
        {
            waterButton.gameObject.SetActive(false);
        }
    }

    IEnumerator StartSequence()
    {
        yield return StartCoroutine(Say("You", "It's scary to be all alone", 4));
        yield return StartCoroutine(Say("You", "I need to make sure to stay hydrated", 6));
        yield return StartCoroutine(Say("You", "I need to preach the word of Earthseed to all!", 7));
    }

    IEnumerator DoDog(ImortalSnail immortalSnail)
    {
        CharacterVals gunmanhere = followerList.Find(characterVals => characterVals.role == CharacterVals.Role.Gunman);
        CharacterVals medichere = followerList.Find(characterVals => characterVals.role == CharacterVals.Role.Medic);
        
        if (gunmanhere != null && medichere != null)
        {
            // TODO fight
        }
        else if(gunmanhere != null)
        {
            gunmanhere.gameObject.transform.GetChild(2).gameObject.SetActive(true); // Gun out
            yield return new WaitForSeconds(1);
            GameObject explosionpart = Instantiate(dogExplosionParticles, immortalSnail.gameObject.transform.position, immortalSnail.gameObject.transform.rotation);
            immortalSnail.Die();
            yield return new WaitForSeconds(1);
            explosionpart.SetActive(false);
            gunmanhere.gameObject.transform.GetChild(2).gameObject.SetActive(false);
        }
        else if (medichere != null)
        {
            
        }
        else
        {
            yield return StartCoroutine(Say("You","I wish I could help the dog..."));
        }
        yield return new  WaitForSeconds(1);
    }
    
    
    void FreeMan(HurtMan man)
    {
        man.freed = true;
        man.painZone.enabled = false;
        ResetHurt();
        playerMovement.walkingSpeed = 400;
        if (man.asFollower != null)
        {
            if (man.asFollower.followerNumber == 1)
            {
                man.gameObject.transform.position = new Vector3(0.8f,44.8f,0);
                man.gameObject.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            }
            StartCoroutine(DialogSequence(man.asFollower));
            Convert(man.asFollower);
        }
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
        hurt1.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color(1,1,1,0);
        hurt2.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = new Color(1,1,1,0);
        hurt2.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>().color = new Color(1,1,1,0);
        hurt1.transform.GetChild(1).gameObject.GetComponent<SpriteRenderer>().color = new Color(1,1,1,0);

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