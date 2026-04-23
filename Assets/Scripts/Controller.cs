using Unity.VisualScripting;
using UnityEngine;

public class Controller : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float jumpSpeed = 20f;

    public float ray = 10f;
    public GameObject Bullet;

    void Update()
    {

        if (Input.GetKey(KeyCode.A))
        {
            this.gameObject.transform.Rotate(Vector3.down * moveSpeed);
        }

        if (Input.GetKey(KeyCode.D))
        {
            this.gameObject.transform.Rotate(Vector3.up * moveSpeed);

        }

        if (Input.GetKey(KeyCode.W) )
        {
            this.gameObject.transform.Translate(Vector3.forward * moveSpeed);

        }

        if (Input.GetKey(KeyCode.S))
        {
            this.gameObject.transform.Translate(Vector3.back * moveSpeed);
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            var rigidbody = this.gameObject.GetComponent<Rigidbody>();
                
               rigidbody.AddForce(Vector3.up * jumpSpeed);

        }


        if (Input.GetKeyDown(KeyCode.F))
        {
            if (Bullet.activeSelf == false)// 총알이 업으면 다시 활성화 
            {
                Bullet.SetActive(true);

            }
            //지금 총알은 하이라키 뷰에 이미 생성된 상태
            //만약 프리팹을 사용한다면 Instantiate(Bullet, this.gameObject.transform.position, this.gameObject.transform.rotation)


            Bullet.transform.position = this.gameObject.transform.position; //총알의 포지션값와 회전값을 이 스크립트의 게임오브젝트와 동일하게 
            Bullet.transform.rotation = this.gameObject.transform.rotation; //조금 더 응용을 하면 총구 역할을 하는 게임오브젝트를 받아서 넣으면 다른 위치에서도 발사 가능할 거 같다! 

            if (Physics.Raycast(this.gameObject.transform.position, this.gameObject.transform.forward, out RaycastHit hit, ray))
            //매개변수: 1.시작점(Position 2.방향(transform.forward) 3.맞은 물체의 정보를 담기(RaycastHit) out은 충돌한 물체의 정보를 담아올 그릇. 4. 길이(float)
            {
                Debug.Log($"{hit.collider.name}처리함!");

               


                hit.collider.gameObject.SetActive(false);//충돌한 게임오브젝트를 비활성화함!

            
            }
        }



    }
}
