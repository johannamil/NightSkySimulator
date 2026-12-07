using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [SerializeField] private Camera maincamera;
    private Vector3 previouspos;
    private Vector3 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("mouse clicked");
            previouspos = maincamera.ScreenToViewportPoint(Input.mousePosition);
        }
        else if (Input.GetMouseButton(0))
        {
            Vector3 newpos = maincamera.ScreenToViewportPoint(Input.mousePosition);
            direction = previouspos - newpos;
            previouspos = newpos;

            float rotationy = -direction.y * 180; // camera moves horizontally
            float rotationx = direction.x * 180; // camera moves vertically
        
            maincamera.transform.Rotate(new Vector3(1, 0, 0), rotationy);
           maincamera.transform.Rotate(new Vector3(0, 1, 0), rotationx, Space.World);
        }   
    }
}
