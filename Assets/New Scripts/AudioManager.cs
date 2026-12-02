using UnityEngine;
using UnityEngine.Events;
using FMOD.Studio;
using FMODUnity;
using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public enum MusicEventType
{
    Calm,
    Explore,
    Combat
}

[System.Serializable]
public struct MusicData
{
    [SerializeField] public MusicEventType musicType;
    public EventReference eventReference;
}

public class AudioManager : MonoBehaviour
{
    [SerializeField] private MusicData[] musicEvents;

    public EventReference eventReference;
    private EventInstance eventInstance;

    public static AudioManager instance;

    private bool inCombat = false;
    public EventReference combatRef;
    private EventInstance combatInstance;

    private Coroutine combatCoroutine;
    
    Dictionary<string, VCA> vcaDictionary = new Dictionary<string, VCA>();
    private VCA vcaVariable;

    void Awake()
    {
        if ((instance != null) && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstance.getDescription(out EventDescription eventDescription);
        eventDescription.getPath(out string eventPath);
        Debug.Log(eventPath);
        Debug.Log(eventReference.Path);
        
        vcaVariable = RuntimeManager.GetVCA("vca:/Music");
        vcaDictionary.Add("Master", vcaVariable);
        
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void Combat()
    {
        
        if (inCombat == false)
        {
            inCombat = true;
            combatInstance.start();
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
        else
        {
            StopCoroutine(combatCoroutine);
            combatCoroutine = StartCoroutine(CombatCoroutine());
        }
    }

    public void MyPublicMethod()
    {
        if (vcaDictionary.ContainsKey("Master"))
        {
            vcaDictionary["Master"].setVolume(1);
            vcaDictionary["Master"].getVolume(out float volume);
            vcaDictionary.Remove("Master");
        }
        
    }
    
    public void PlaySound(string soundName)
    {
        Debug.Log("Playing sound: " + soundName);
    }

    public void PlayMusic()
    {
        eventInstance = RuntimeManager.CreateInstance(eventReference);
        eventInstance.start();
        Debug.Log("Playing music");
    }

    private IEnumerator CombatCoroutine()
    {
        yield return new WaitForSeconds(2);
        combatInstance.stop(STOP_MODE.ALLOWFADEOUT);
        inCombat = false;
    }
}