using UnityEngine;

public class RotateWeapon : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 720f;
    [SerializeField] private float lifeTime = 3f;

    private void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    private void Update()
    {
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);
    }
}
