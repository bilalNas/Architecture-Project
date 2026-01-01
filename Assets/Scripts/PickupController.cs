using UnityEngine;
using UnityEngine.Rendering;

public class PickupController : MonoBehaviour
{
    public float pickupDistance = 2f;

    [SerializeField] private Transform playerCameraTranform;
    [SerializeField] private Transform objectGrabPointTransform;
    [SerializeField] private LayerMask pickupLayerMask;

    private ObjectGrabbable objectGrabbable;

    // Update is called once per frame
    void Update()
    {
        //picking up and dropping an object
        PickupObject();

        //consume an object after picking up
        ConsumeObject();
    }

    private void PickupObject()
    {
        if (Input.GetMouseButtonDown(0))
        {
            //not carrying an object, can grab
            if (objectGrabbable == null)
            {
                Physics.Raycast(playerCameraTranform.position, playerCameraTranform.forward, out RaycastHit raycastHit, pickupDistance, pickupLayerMask);
                if (raycastHit.transform.TryGetComponent(out objectGrabbable))
                {
                    objectGrabbable.Grab(objectGrabPointTransform);
                }
            }

            //carrying an object, can drop
            else
            {
                objectGrabbable.Drop();
                objectGrabbable = null;
            }

        }
    }

    private void ConsumeObject()
    {
        if (Input.GetKeyDown(KeyCode.E) && objectGrabbable != null)
        {
            objectGrabbable.Consume();
            objectGrabbable = null;
        }
    }
}
