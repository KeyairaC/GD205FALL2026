 using UnityEngine;
using UnityEngine.InputSystem;
public class ShipMove : MonoBehaviour
{

    InputAction moveAction;
    InputAction lookAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        lookAction = InputSystem.actions.FindAction("Look");
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 rawMove = moveAction.ReadValue<Vector2>();
        Debug.Log("Raw Move input = " + rawMove);
        Vector3 directionMove = new Vector3(rawMove.x, 0f, rawMove.y);

        GetComponent<Rigidbody>().AddRelativeForce(directionMove);

        if (rawMove == Vector2.zero)
        {
            GetComponent<Rigidbody>().Sleep();
        }
        
        Vector2 rawLook = lookAction.ReadValue<Vector2>();
        Debug.Log("Raw Look input = " + rawLook);
        
        Vector3 look = new Vector3(rawLook.y,rawLook.x, 0f);
        transform.Rotate(look);
        
    }
}
