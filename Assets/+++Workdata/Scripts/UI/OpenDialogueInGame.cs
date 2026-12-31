using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.EventSystems;

public class OpenDialogueInGame : MonoBehaviour
{
    public static Action OnOpenPause;
    public static Action OnDeath;
    
    public GameObject PauseMenu;
    public GameObject GameOverScreen;
    public GameObject EndOfGameMenu;
    public GameObject OptionsMenu;
    public GameObject InventoryScreen;
    public GameObject HUD;
    public GameObject Hotbar;
    
    public GameObject Player;
    
    private GameObject _currentMenu;

    private bool _isPaused = false;
    private bool _noOtherMenuActive = true;
    public bool _anyMenuActive = false;
    public bool _dialogueActive = false;

    public bool pauseOn = false;
    public bool inventoryOn = false;


    private void OnEnable()
    {
        OnOpenPause += Pause;
        OnDeath += OpenGameOverScreen;
    }
    
    private void OnDisable()
    {
        OnOpenPause -= Pause;
        OnDeath -= OpenGameOverScreen;
    }

    private void Update()
    {
        if (_dialogueActive)
        {
            HUD.SetActive(false);
            Hotbar.SetActive(false);
        }
        else
        {
            if (_anyMenuActive == true)
            {
                HUD.SetActive(false);
                Hotbar.SetActive(false);
            }

            if (_anyMenuActive == false)
            {
                HUD.SetActive(true);
                Hotbar.SetActive(true);
            }
        }
    }

    public void SetDialogueBool(bool _bool)
    {
        _dialogueActive = _bool;
    }
    
    public void Pause()                                                                 // PauseMenu       
    {
        if (_dialogueActive) return;
        
        if (!_isPaused && _noOtherMenuActive && !inventoryOn)                                                                           // Erster Druck auf Escape --> Oeffnen; es darf kein anderes Menu offen sein
        {
            PauseMenu.SetActive(true);
            Time.timeScale = 0;                                                                                         // Spiel gefreezed
            _isPaused = true;
            
            _anyMenuActive = true;
            pauseOn = true;
            _currentMenu = PauseMenu;
            
            GetComponent<InventorySystem>().SetPauseBool(true);
        }
       else if (_isPaused && _noOtherMenuActive && !inventoryOn)                                                                        // Zweiter Druck auf Escape --> Schließen; es darf kein anderes Menu offen sein
        {
            PauseMenu.SetActive(false);
            OptionsMenu.SetActive(false);
            Time.timeScale = 1;                                                                                         // Spiel laeuft wieder
            _isPaused = false;
            _anyMenuActive = false;
            pauseOn = false;
            _currentMenu = null;
            
            GetComponent<InventorySystem>().SetPauseBool(false);
        } 
    }

    public void OpenInventory(InputAction.CallbackContext ctx)
    {
        if (_dialogueActive) return;
        
        if (!_isPaused && _noOtherMenuActive && !pauseOn)                                                               // Erster Druck auf Tab --> Oeffnen; es darf kein anderes Menu offen sein
        {
            InventoryScreen.SetActive(true);
            Time.timeScale = 0;                                                                                         // Spiel gefreezed
            _isPaused = true;
            //  Player.GetComponent<PlayerController>().SetPaused(true);
            
            _anyMenuActive = true;
            inventoryOn = true;
            _currentMenu = InventoryScreen;
            
           // Player.GetComponent<PlayerInput>().DisableInput();
        }
        else if (_isPaused && _noOtherMenuActive && !pauseOn)                                                           // Zweiter Druck auf Tab --> Schließen; es darf kein anderes Menu offen sein
        {
            InventoryScreen.SetActive(false); 
            Time.timeScale = 1;                                                                                         // Spiel laeuft wieder
            _isPaused = false;
            _anyMenuActive = false;
            inventoryOn = false;
            _currentMenu = null;
            
          //  Player.GetComponent<PlayerInput>().EnableInput();

            //  Player.GetComponent<PlayerController>().SetPaused(false);
        } 
    }
    

    public void Button_Resume()                                                                                         // Button im Pause Menu als zweiter Weg zum Schließen
    {
        if (_dialogueActive) return;
        
        _currentMenu.SetActive(false); 
        Time.timeScale = 1; 
        _isPaused = false;
        _anyMenuActive = false;
        _currentMenu = null;
       // Player.GetComponent<PlayerController>().SetPaused(false);
    }
    
    public void OpenGameOverScreen()                                                                                    // Aufgerufen wenn Player dead über GameOver() in PlayerInformation
    {
        if (_dialogueActive) return;
        
        GameOverScreen.SetActive(true);
        Time.timeScale = 0; 
        _isPaused = true;
        _noOtherMenuActive = false;
        _anyMenuActive = true;
        _currentMenu = GameOverScreen;
    }

    public void OpenEndOfGameMenu()                                                                                     // Aufgerufen wenn Finish Zone erreicht über PlayerZoneCheck
    {
        EndOfGameMenu.SetActive(true);
        _noOtherMenuActive = false;
        Time.timeScale = 0; 
        //Player.GetComponent<PlayerController>().SetPaused(true);
        _currentMenu = EndOfGameMenu;
        _anyMenuActive = true;
    }
    
    public void OpenOptionsMenu()                                                                                    // Aufgerufen wenn Player dead über GameOver() in PlayerInformation
    {
        if (_dialogueActive) return;
        
        _currentMenu.SetActive(false);
        OptionsMenu.SetActive(true);
        Time.timeScale = 0; 
        _isPaused = true;
        _noOtherMenuActive = true;
        _anyMenuActive = true;
        _currentMenu = OptionsMenu;
    }
    
    public void OpenPauseMenu()
    {
        if (_dialogueActive) return;
        
        _currentMenu.SetActive(false);
        PauseMenu.SetActive(true);
        Time.timeScale = 0; 
        _currentMenu = PauseMenu;
    }
    
    public GameObject ReturnCurrentMenu()
    {
        return _currentMenu;
    }
}