using UnityEngine;
using UnityEngine.InputSystem;
public class Cyclops : MonoBehaviour
{
    InputAction cursorAction;
    public float ExplosionForce = 5f;
    public float ExplosionRadius = 5f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cursorAction = InputSystem.actions.FindAction("Point");
    }

    // Update is called once per frame
    void Update()
    {
        Ray beam = Camera.main.ScreenPointToRay(cursorAction.ReadValue<Vector2>());
        RaycastHit beamHit = new RaycastHit();

        if (Physics.Raycast(beam, out beamHit)){
            Debug.Log("cyclops hit " + beamHit.collider.name);
            beamHit.rigidbody.AddExplosionForce(ExplosionForce, beamHit.point, ExplosionRadius);
        }
    }
}    

