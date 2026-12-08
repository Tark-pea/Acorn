using UnityEngine;

public class CharacterVals : MonoBehaviour
{
    private bool _talkedTo;
    public int followerNumber;
    
    
    public CharacterVals()
    {
        _talkedTo = false;
    }
    public bool talkedTo
    {
        get { return _talkedTo; }
        set { _talkedTo = value; }
    }

    public int followersNumber
    {
        get { return followerNumber; }
        set { followerNumber = value; }
    }
}
