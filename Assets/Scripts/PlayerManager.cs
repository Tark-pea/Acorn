using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class PlayerManager : MonoBehaviour
{
    // Pain
    public GameObject hurt1;
    public GameObject hurt2;
    public GameObject hurt3;
    
    public GameObject preachButton;
    public GameObject waterButton;
    public GameObject followerAdditionLbl;
    
    public float hurtCount;

    public float waterCount;
    
    private PlayerMovement playerMovement;
    
    public CharacterVals[] followers = new CharacterVals[10];
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ResetHurt();
        preachButton.SetActive(false);
        waterButton.SetActive(false);
        waterCount = 0;
        followerAdditionLbl.SetActive(false);
        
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
            hurtCount += Time.deltaTime;
        }

        if (other.gameObject.CompareTag("atheist"))
        {
            preachButton.gameObject.SetActive(true);
            if (Input.GetKey(KeyCode.E))
            {
                Preach(other.gameObject);
            }
        }

        if (other.gameObject.CompareTag("water"))
        {
            waterButton.SetActive(true);
            if (Input.GetKey(KeyCode.E))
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

        if (other.gameObject.CompareTag("atheist") || other.gameObject.CompareTag("ally"))
        {
            preachButton.gameObject.SetActive(false);
        }
    }

    public void GetWater()
    {
        
    }

    public void Preach(GameObject other)
    {
        other.gameObject.tag = "ally";

        CharacterVals charVal = other.GetComponent<CharacterVals>();
        if (charVal.talkedTo)
        {
            return;
        }
        charVal.talkedTo = true;
        preachButton.gameObject.SetActive(false);
        int number = (new System.Random()).Next(1, 10);
        if (number <= 3)
        {
            Debug.Log("You converted him");
            other.transform.GetChild(1).gameObject.SetActive(true);
            StartCoroutine(AddFollower(charVal));
        }
        else
        {
            Debug.Log("BRAYDON");
            other.transform.GetChild(2).gameObject.SetActive(true);
            
        }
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
        followers[charVal.followerNumber] = charVal;
        followerAdditionLbl.SetActive(true);
        yield return new WaitForSeconds(4);
        followerAdditionLbl.SetActive(false);
    }
    
}