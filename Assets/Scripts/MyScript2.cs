using UnityEngine;

public class MyScript2 : MonoBehaviour
{

    private bool fixedUpdateCall = false;
    private bool UpdateCall = false;
    private bool lateUpdateCall = false;


    private void Awake()
    {
        Debug.Log($"{this.gameObject.name}³­ Awake Áö·Õ");
    }

    private void OnEnable()
    {
        Debug.Log($"{this.gameObject.name}³­ OnEnable Áö·Õ");

    }
    private void Start()
    {
        Debug.Log($"{this.gameObject.name}³­ Start Áö·Õ");

    }

    private void FixedUpdate()
    {
        if (fixedUpdateCall==true)
        {
            return;
        }
        Debug.Log($"{this.gameObject.name}³­ FixedUpdate Áö·Õ");

        fixedUpdateCall = true;
    }
    private void Update()
    {

        if (UpdateCall==true)
        {
            return;
        }

        Debug.Log($"{this.gameObject.name}³­ Update Áö·Õ");

        UpdateCall = true;

    }
    private void LateUpdate()
    {
        if (lateUpdateCall == true)
        {
            return;
        }

        Debug.Log($"{this.gameObject.name}³­ LateUpdate Áö·Õ");

        lateUpdateCall = true;

        Destroy(gameObject);

    }

    private void OnDisable()
    {
        Debug.Log($"{this.gameObject.name}³­ OnDisable Áö·Õ");

    }

    private void OnDestroy()
    {
        Debug.Log($"{this.name}³­ OnDestroy Áö·Õ");

    }

}
