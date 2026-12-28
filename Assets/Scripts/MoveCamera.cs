using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private Transform headPos;

    void Start()
    {
        
    }

    void Update()
    {
        transform.position = headPos.position;
    }
}
