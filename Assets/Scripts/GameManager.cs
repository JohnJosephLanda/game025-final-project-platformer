using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private string _CurrentScene;
    private string _PrevScene;
    private int _RespawnLocationInScene = 0; // starts at 0

    private bool _DoubleJumpUnlocked = false;
    private bool _DashUnlocked = false;
    private int _Sanity = 100;
    private float _FlashlightInnerAngle = 10f;
    private float _FlashlightOuterAngle = 10f;
    
    // private GameObject playerObject;
    private BasicPlayerMovement playerScript;





    void Awake()
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag("gameManager");

        if (objs.Length > 1)
        {
            Debug.Log("Deleted game manager clone");
            Destroy(this.gameObject);
        }

        DontDestroyOnLoad(this.gameObject);
        
        SceneRespawnSetup("Mansion1", 0); // script is located in level 1 and needs the respawn to be set up there

        Debug.Log("finished awake function");
    }

    void Start()
    {
        // EnterSceneChecklist("Mansion1", 0);
    }





    public void StartGame()
    {
        SceneManager.LoadScene("Mansion1");
        SceneRespawnSetup("Mansion1", 0);
    }

    public void ChangeSceneProcess(string sceneName, int spawnLocation) {
        UpdatePlayerStatus();
        SceneManager.LoadScene(sceneName);
        SceneRespawnSetup(sceneName, spawnLocation);
        // EnterSceneChecklist(sceneName, spawnLocation); // will be called by player script if needed
    }

    public void EnterSceneChecklist(string currentScene, int respawnLocation)
    {
        // Debug.Log("started scene checklist");
        // SetDependencies(); // individual scripts can do this themselves
        
        // SceneRespawnSetup(currentScene, respawnLocation);
        // Debug.Log("respawn setup function finished");
        
        GetPlayerAttributes();
        // Debug.Log("get player attribute function finished");
        
        SetPlayerAttributes();
        // Debug.Log("set player attribute function finished");

        playerScript.SpawnToCorrectLocation();
        // Debug.Log(this._CurrentScene+this._PrevScene+respawnLocation+_RespawnLocationInScene);
    }







    private void UpdatePlayerStatus()
    {
        if (playerScript == null) {GetPlayerAttributes();}

        _FlashlightInnerAngle = playerScript.GetFlashlightInnerAngle();
        _FlashlightOuterAngle = playerScript.GetFlashlightOuterAngle();
        _DoubleJumpUnlocked = playerScript.GetDoubleJumpUnlocked();
        _DashUnlocked = playerScript.GetDashUnlocked();
        _Sanity = playerScript.GetSanity();
    }


    public void SceneRespawnSetup(string currentScene, int respawnLocation)
    {
        _PrevScene = _CurrentScene;
        _CurrentScene = currentScene;
        _RespawnLocationInScene = respawnLocation;
        // Debug.Log(this._CurrentScene+respawnLocation+_RespawnLocationInScene);
    }



    private void GetPlayerAttributes()
    {
        playerScript = FindObjectsByType<BasicPlayerMovement>(FindObjectsSortMode.None)[0]; // assumes there's only one player
    }



    private void SetPlayerAttributes()
    {
        playerScript.SetFlashlightSize(_FlashlightInnerAngle, _FlashlightOuterAngle);
        playerScript.SetAbilities(_DoubleJumpUnlocked, _DashUnlocked);
        playerScript.SetSanity(_Sanity);
    }







    /*
    Getters and setters
    */

    public string GetCurrentSceneName() { return _CurrentScene; }

    public int GetRespawnLocation() { return _RespawnLocationInScene; }

    public void ResetSanity() { _Sanity = 100; }
}