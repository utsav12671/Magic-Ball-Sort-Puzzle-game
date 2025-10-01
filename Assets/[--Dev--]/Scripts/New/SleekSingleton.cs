using UnityEngine;

public class SleekSingleton<T> : MonoBehaviour where T:SleekSingleton<T>
{
    public static T Instance { get; private set; }

    protected virtual void Awake()
    {
        if (Instance==null)
        {
            Instance = (T) this;
            DontDestroyOnLoad(gameObject);
            OnInit();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnInit()
    {

    }
}