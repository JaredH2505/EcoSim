using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//Singleton Core gamestate manager script
public class GameplayManager : MonoBehaviour
{

    public enum GameState { Standard, Dialog, Paused, Inventory, Trade };
    //Singleton reference
    public static GameplayManager Instance { get; private set; }
    //Property to get Fader Ui object
    public Fader Fader{ get => fader; }
    //Property to get current state
    public GameState State { get => state; }

    //Property to get and privatly set Scene information
    public SceneDetails CurrentScene { get; private set; }
    public SceneDetails PreviousScene { get; private set; }

    //References to current and previous state
    private GameState state = GameState.Inventory;
    private GameState previousState;
    //Reference to dialog manager
    private DialogManager dialogManager;
    //Refercence to player object
    [SerializeField] private GameObject player;
    //Reference to player script
    private PlayerController playerController;
    //Reference to fader script
    private Fader fader;
    //Refercence to playerInventory object
    [SerializeField] private GameObject playerInventoryObject;
    //Reference to playerInventory
    private PlayerInventory playerInventory;
    private TradeManager tradeManager;
    [SerializeField] NPCInventory startNPCInventory;
    [SerializeField] public EcosimManager ecosimManager;

    //Setup Singleton and populate references
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }

        playerController = player.GetComponent<PlayerController>();
        dialogManager = GetComponent<DialogManager>();
        fader = GetComponent<Fader>();
        playerInventory = playerInventoryObject.GetComponent<PlayerInventory>();
        tradeManager = TradeManager.Instance;
        tradeManager.SetNPCInventory(startNPCInventory);
        EcoSimBridge.SetCurrentEcoEngine(ecosimManager.simulations["sim1"]);
        EcoSimBridge.RegisterScriptableObjectWithConfig("Assets/Scripts/Gameplay/Data/");



        
    }
    //Adjust state so game is paused
    public void PauseGame(bool pause)
    {
        if (pause)
        {
            previousState = state;
            state = GameState.Paused;
        }
        else
        {
            state = previousState;
        }
    }
    //Update scene details
    public void SetCurrentScene(SceneDetails scene)
    {
        PreviousScene = CurrentScene;
        CurrentScene = scene;
    }

    //Subscribe to dialog manager events
    void Start()
    {
        dialogManager.OnShowDialog += () => { state = GameState.Dialog; };
        dialogManager.OnHideDialog += () => { state = GameState.Standard; };
        playerInventory.OnShowInventory += () => { state = GameState.Inventory; };
        playerInventory.OnHideInventory += () => { state = GameState.Standard; };
        tradeManager.OnShowTradeWindow += () => { state = GameState.Trade; };
        tradeManager.OnHideTradeWindow += () => { state = GameState.Standard; };

        playerInventory.HideInventory();
    }

    //Based on game state pass updates to correct objects
    void Update()
    {
        if(state == GameState.Standard)
        {
            playerController.DoUpdate();
            ecosimManager.DoUpdate();
        }else if (state == GameState.Dialog)
        {
            dialogManager.DoUpdate();
        }else if(state == GameState.Inventory)
        {
            playerInventory.DoUpdate();
        }else if(state==GameState.Trade)
        {
            tradeManager.DoUpdate();
        }
    }
}
