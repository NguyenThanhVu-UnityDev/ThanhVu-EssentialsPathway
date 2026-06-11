using UnityEngine;
using UnityEngine.InputSystem;

public class Collectible : MonoBehaviour
{
    [SerializeField] float rotateSpeed = 1.0f;
    [SerializeField] float jumpSpeed = 1.0f;
    [SerializeField] ParticleSystem collectedEffect;

    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        if (collectedEffect != null)
        {
            Instantiate(collectedEffect, transform.position, Quaternion.identity);
        }
        Destroy(gameObject);
    }
}
