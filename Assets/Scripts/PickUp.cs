using System.Data;
using UnityEngine;

public class PickUp : MonoBehaviour
{
    [SerializeField] GameObject effectPrefab;

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            //取得数を加算
            StarCounter.Instance.GetStar();

            //星が取得できたことをプレイヤーに教える
            

            //エフェクト
            Instantiate(effectPrefab,transform.position,
                Quaternion.identity);


            Destroy(gameObject);
        }
    }
}
