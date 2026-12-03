using UnityEngine;

public class SuivreZ : MonoBehaviour
{
    public Transform joueur;
    public float x = 8f;
    public float y = 1.5f;
    void LateUpdate()
    {
        transform.position = new Vector3(x, y, joueur.position.z);
    }
}