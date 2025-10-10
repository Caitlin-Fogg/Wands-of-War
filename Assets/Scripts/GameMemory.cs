using UnityEngine;

public class GameMemory : MonoBehaviour
{
    private static GameMemory instance;
    public static GameMemory Instance => instance;

    private bool wand = false;  //true if player has any wand
    private bool eternalWand = false;   //only true if player has correct wand
    private int prevScene;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        else
        {
            Destroy(gameObject);
        }
    }

    public bool getWand()
    {
        return wand;
    }

    public void setWand(bool w)
    {
        wand = w;
    }

    public bool getEternalWand()
    {
        return eternalWand;
    }

    public void setEternalWand(bool w)
    {
        eternalWand = w;
    }

    public void setScene(int scene)
    {
        prevScene = scene;
    }

    public int getScene()
    {
        return prevScene;
    }
}
