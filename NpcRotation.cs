using UnityEngine;

public class NpcRotation : MonoBehaviour
{
    private Transform target;
    public float speed = 2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 arah = target.position - transform.position;
        float angle = Mathf.Atan2(arah.y, arah.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle + 90);

        Vector2 koordinat = new Vector2(0, -1);
        transform.Translate(koordinat * speed * Time.deltaTime);
    }
}
