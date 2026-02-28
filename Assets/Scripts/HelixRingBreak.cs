using UnityEngine;

public class HelixRingBreak : MonoBehaviour
{
    bool destroyed = false;

    void Start()
    {
        GameManager.Instance.RegisterRing(this); 
    }

    public void Break()
    {
        if (destroyed) return;
        destroyed = true;

       
        GameManager.Instance.UnregisterRing(this);

    
        Destroy(gameObject);
    }
}