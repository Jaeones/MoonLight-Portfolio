using UnityEngine;
using TMPro; // TextMeshPro 필수

public class Damage : MonoBehaviour
{
    public float moveSpeed = 2.0f; // 텍스트가 올라가는 속도
    public float destroyTime = 1.0f; // 텍스트가 사라지는 시간

    private TMP_Text textComponent;
    private Color alphaColor;

    void Start()
    {
        textComponent = GetComponent<TMP_Text>();
        alphaColor = textComponent.color;

        // 설정된 시간 뒤에 오브젝트 파괴 (메모리 정리)
        Destroy(gameObject, destroyTime);
    }

    void Update()
    {
        // 1. 위로 이동
        transform.Translate(Vector3.up * moveSpeed * Time.deltaTime);

        // 2. 점점 투명해짐 (페이드 아웃 효과)
        if (textComponent != null)
        {
            alphaColor.a = Mathf.Lerp(alphaColor.a, 0, Time.deltaTime * (moveSpeed));
            textComponent.color = alphaColor;
        }
    }

    // 외부에서 데미지 수치를 설정할 때 부르는 함수
    public void SetDamage(float damage)
    {
        if (textComponent == null) textComponent = GetComponent<TMP_Text>();
        textComponent.text = damage.ToString();
    }
}