using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject statementPanel;
    public void StartGame()
    {
        SceneManager.LoadScene("Main");
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Q))
        {
            statementPanel.SetActive(false);
        }
    }
}
