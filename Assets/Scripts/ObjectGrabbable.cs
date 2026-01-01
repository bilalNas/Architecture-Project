using UnityEngine;

public class ObjectGrabbable : MonoBehaviour
{
    private Rigidbody rb;
    private Transform objectGrabPointTransform;
    private float lerpSpeed = 10f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();   
    }
    public void Grab (Transform objectGrabPointTransform)
    {
        this.objectGrabPointTransform = objectGrabPointTransform;
        rb.useGravity = false;
    }

    public void Drop()
    {
        this.objectGrabPointTransform = null;
        rb.useGravity = true;
    }

    public void Consume()
    {
        StaminaSystem stamina = FindObjectOfType<StaminaSystem>();
        stamina.Replenish();
        //Destroy gameobject upon consumption
        Debug.Log($"{gameObject.name} has been consumed.");
        Destroy(gameObject);
    }

    private void FixedUpdate()
    {
        if (objectGrabPointTransform != null)
        {
            Vector3 newPosition = Vector3.Lerp(transform.position, objectGrabPointTransform.position, Time.deltaTime * lerpSpeed);
            rb.MovePosition(newPosition);
        }
    }
}
