using System.Collections;
using System.Collections.Generic;
using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class TheLeekQuest : MonoBehaviour
{
    [Header("Triggers")]
    public GameObject leekTrigger;
    public GameObject marketSellerTrigger;

    [Header("UI Elements")]
    public GameObject pressToTalkUI;
    public GameObject pressToPickUpUI;
    public GameObject pressToGiveUI;
    public GameObject leekUIImage;
    [Header("Items")]
    public GameObject leekToCollect;
    public GameObject leekToGive;
    public bool questStarted;
    bool doesPlayerHaveLeek;

    [SerializeField] EventReference pickupSoundEvent;
    private EventInstance pickupSoundInstance;
    [SerializeField] EventReference questStartEvent;
    private EventInstance questStartInstance;
    [SerializeField] EventReference questEndEvent;
    private EventInstance questEndInstance;
      [SerializeField] EventReference DialogueEventComplete;
    private EventInstance DialogueInstanceComplete;
        [SerializeField] EventReference Dialogue2EventComplete;
    private EventInstance Dialogue2InstanceComplete;

    [SerializeField] GameObject shopKeeper;
    // Start is called before the first frame update
    void Start()
    {
        questStarted = false;
        pressToGiveUI.SetActive(false);
        pressToPickUpUI.SetActive(false);
        pressToTalkUI.SetActive(false);
        leekToGive.SetActive(false);
        leekUIImage.SetActive(false);
        pickupSoundInstance = RuntimeManager.CreateInstance(pickupSoundEvent);
        questStartInstance = RuntimeManager.CreateInstance(questStartEvent);
        questEndInstance = RuntimeManager.CreateInstance(questEndEvent);
        DialogueInstanceComplete = RuntimeManager.CreateInstance(DialogueEventComplete);
        Dialogue2InstanceComplete = RuntimeManager.CreateInstance(Dialogue2EventComplete);
    }

    // Update is called once per frame
    void Update()
    {
        LeekPickup();
        MarketSellerStart();
        MarketSellerEnd();

        DialogueInstanceComplete.set3DAttributes(RuntimeUtils.To3DAttributes(shopKeeper));
        Dialogue2InstanceComplete.set3DAttributes(RuntimeUtils.To3DAttributes(shopKeeper));
    }

    void MarketSellerStart()
    {
        if (marketSellerTrigger.GetComponent<MarketSellerTrigger>().playerIsInMarketSellerTrigger == true && questStarted == false)
        {
            pressToTalkUI.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                //Add your conversation here
                questStartInstance.start();
                DialogueInstanceComplete.start();
                questStarted = true;
                pressToTalkUI.SetActive(false);
                
            }
        }
    }
    void LeekPickup()
    {
        if (questStarted == true && leekTrigger.GetComponent<LeekPickup>().playerIsInLeekTrigger == true)
        {
            if (doesPlayerHaveLeek == false)
            {
                pressToPickUpUI.SetActive(true);
                if (Input.GetKeyDown(KeyCode.E))
                {
                    pressToPickUpUI.SetActive(false);
                    Destroy(leekToCollect);
                    doesPlayerHaveLeek = true;
                    leekUIImage.SetActive(true);
                    pickupSoundInstance.start();
                }
            }
        }
    }
    void MarketSellerEnd()
    {
        if (doesPlayerHaveLeek == true && marketSellerTrigger.GetComponent<MarketSellerTrigger>().playerIsInMarketSellerTrigger == true)
        {
            pressToGiveUI.SetActive(true);
            if (Input.GetKeyDown(KeyCode.E))
            {
                questEndInstance.start();
                doesPlayerHaveLeek = false;
                pressToGiveUI.SetActive(false);
                Dialogue2InstanceComplete.start();
                leekToGive.SetActive(true);
                leekUIImage.SetActive(false);
            }
        }
    }


}
