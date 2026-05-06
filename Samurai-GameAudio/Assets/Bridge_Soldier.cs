using UnityEngine;
using FMODUnity;
using FMOD.Studio;


public class Bridge_Solider_Voice : MonoBehaviour

{
    [SerializeField] private EventReference Bridge_Solider;
    private EventInstance Bridge_Soldier_Instance;
    private int Collision_Count;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Bridge_Soldier_Instance = RuntimeManager.CreateInstance(Bridge_Solider);
        Collision_Count = -1;
    }

    // Update is called once per frame
    void Update()
    {
        Bridge_Soldier_Instance.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));
        
    }
    void OnTriggerEnter(Collider player)
    {
        if (player.CompareTag("Player"))
        {
            
            if (Collision_Count <= 1)
            {
                Collision_Count++;
            }



            print(Collision_Count);

            Bridge_Soldier_Instance.setParameterByName("Bridge Soldier", Collision_Count);
            Bridge_Soldier_Instance.start();
        }
    }

}

