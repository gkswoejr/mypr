using UnityEngine;

public class BulletMove : MonoBehaviour
{
    public float speed;
    private void Update()
    {
        this.gameObject.transform.Translate(Vector3.forward * speed*Time.deltaTime);
    }

}
