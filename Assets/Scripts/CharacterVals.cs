using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class CharacterVals : MonoBehaviour
{
    private int _talkedTo;
    public int followerNumber;
    
    public enum State { Unmet, Asked, Follower }
    public enum Role { None, Carrier, Medic, Gunman }
    public Role role;
    public State state = State.Unmet;
    public string displayName;
    public int trustVal, trustNeededNumber = 3;
    
    public List<string> dialogText = new List<string>();
    
    public CharacterVals()
    {
        _talkedTo = 0;
    }
    public int talkedTo
    {
        get { return _talkedTo; }
        set { _talkedTo = value; }
    }

    public int followersNumber
    {
        get { return followerNumber; }
        set { followerNumber = value; }
    }

    public int trust
    {
        get { return trustVal; }
        set { trustVal = value; }
    }
    public int trustNeeded
    {
        get { return trustNeededNumber; }
        set { trustNeededNumber = value; }
    }

    public string GetName()
    {
        return name;
    }

    public List<string> GetDialogText()
    {
        return dialogText;
    }
    
}
