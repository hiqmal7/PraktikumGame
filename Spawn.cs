using UnityEngine;

public class Spawn : MonoBehaviour
{
    public GameObject ObjectSpawn;

    // Lokasi Spawn
    Vector2 koordinat = new Vector2(-1.114f, 0.811f);

    void Spawner()
    {
        Instantiate(ObjectSpawn, koordinat, Quaternion.identity);
    }

    private void Start()
    {
        InvokeRepeating(nameof(Spawner), 1, 1);
    }

}
