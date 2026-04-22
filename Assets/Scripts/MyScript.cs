using UnityEngine;

public class MyScript : MonoBehaviour
{
    public GameObject SpawnTaget; //생성할 타겟게임오브젝트
    public Transform SpawnPoint;  //생성할 위치
    public GameObject Root_InstanceRoot; //부모로 지정할 게임오브젝트

    private void Spawn()
    {
        var gObj = Instantiate(SpawnTaget, SpawnPoint.position, Quaternion.identity, Root_InstanceRoot.transform);
        gObj.name = "Name"; //이제 Root_InstanceRoot의 자식으로 Name이란 이름으로 생성이 된다
    }


    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Spawn();
            Spawn();
            Spawn();

            //생성을 3번씩 해버리자

        }
    }
}
