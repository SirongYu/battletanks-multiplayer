using UnityEngine;
public class SingletonMono<T> : MonoBehaviour where T : SingletonMono<T>
{
    public bool Global = true;

    private static T m_instance = default;

    public static T Instance
    {
        get
        {
            if (m_instance == null)
            {
                m_instance = FindObjectOfType<T>();
            }
            return m_instance;
        }
    }
    private void Awake()
    {
        if (Global)
        {
            if (m_instance != null && m_instance != this.gameObject.GetComponent<T>())
            {
                Destroy(this.gameObject);
                return;
            }
            DontDestroyOnLoad(this.gameObject);
            m_instance = this.gameObject.GetComponent<T>();
        }
        this.OnStart();
    }
    
    /// <summary>
    /// 生命周期在Awake
    /// </summary>
    protected virtual void OnStart() { }
}