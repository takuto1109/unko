using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [SerializeField, Tooltip("開始点")] Transform startPoint;
    [SerializeField, Tooltip("終了点")] Transform endPoint;
    [SerializeField, Tooltip("生成親")] Transform parent;


    [SerializeField, Tooltip("生成間隔")] float interval = 2.0f;
    [SerializeField, Tooltip("星プレハブ")] GameObject starPrefab;

    float timer;     //経過時間

    // Update is called once per frame
    void Update()
    {
        timer += Time.deltaTime;
        if (timer > interval)
        {
            timer = 0.0f;
            Instantiate(starPrefab, GetPoint(), Quaternion.identity,parent);
        }
    }

    private Vector3 GetPoint()
    {
        Vector3 sPos = startPoint.position;
        Vector3 ePos = endPoint.position;

        float x = Random.Range(sPos.x,ePos.x);
        float y = Random.Range(sPos.y,ePos.y);
        float z = Random.Range(sPos.z,ePos.z);

        return new Vector3(x,y,z);
    }

}
