using UnityEngine;

public class MyScript : MonoBehaviour
{    private void Awake()
    {
        MyCsScript myCsScript = new MyCsScript();

        myCsScript.Apple();


        Debug.Log("충돌 발생!");
    }
}
