using UnityEngine;
using FMODUnity;
using FMOD.Studio;


public class Grass_Sound : MonoBehaviour

{
    [SerializeField] private EventReference Grass_Sound_Noise;
    private EventInstance Grass_Sound_Noise_Instance;
    private int Collision_Count;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Grass_Sound_Noise_Instance = RuntimeManager.CreateInstance(Grass_Sound_Noise);
        Collision_Count = 0;
    }

    // Update is called once per frame
    void Update()
    {
        Grass_Sound_Noise_Instance.set3DAttributes(RuntimeUtils.To3DAttributes(gameObject));
    }
    void OnTriggerEnter(Collider player)
    {
        if (player.CompareTag("Player"))
        {
            Collision_Count=Random.Range(0, 11);
            print(Collision_Count);

            Grass_Sound_Noise_Instance.setParameterByName("Grass Sounds", Collision_Count);
            Grass_Sound_Noise_Instance.start();
        }
    }

    void OnTriggerExit(Collider player)
    {
        if (player.CompareTag("Player"))
            {
                Collision_Count=Random.Range(0, 11);
                print(Collision_Count);

                Grass_Sound_Noise_Instance.setParameterByName("Grass Sounds", Collision_Count);
                Grass_Sound_Noise_Instance.start();
            }
        }
}
