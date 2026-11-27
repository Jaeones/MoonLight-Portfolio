using UnityEngine;

public class AutoDestroy : MonoBehaviour
{
    // 생성되고 1초 뒤에 스스로 파괴
    void Start()
    {
        Destroy(gameObject, 0.5f);
    }
}