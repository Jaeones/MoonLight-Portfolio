using UnityEngine;
using System.Collections.Generic;

public class TrainingPopup : MonoBehaviour
{
    [Header("연결할 것들")]
    public Transform contentTransform; // ScrollView 안의 Content 오브젝트
    public GameObject slotPrefab;      // 문하생 프리팹(DiscipleSlot)
    public GameManage gameManager;     // 레벨 정보를 가져올 매니저

    // [중요] Start 대신 OnEnable 사용
    // 팝업이 켜질 때마다 실행되는 함수입니다.
    void OnEnable()
    {
        // 매니저가 연결 안 되어있으면 찾기
        if (gameManager == null)
        {
            gameManager = FindFirstObjectByType<GameManage>();
        }

        RefreshList();
    }

    public void RefreshList()
    {
        if (gameManager == null) return;

        // 1. 기존에 있던 문하생 싹 지우기 (초기화)
        // 이걸 안 하면 팝업 켤 때마다 기존 인원에 +@가 되어서 엄청 많아집니다.
        foreach (Transform child in contentTransform)
        {
            Destroy(child.gameObject);
        }

        int discipleCount = 0;

        if (gameManager.level >= 10)
        {   
            discipleCount = gameManager.level - 9;
        }

        // (선택사항) 너무 많아지는게 걱정되면 최대치를 정할 수도 있습니다.
        if (discipleCount > 100) discipleCount = 100; 

        for (int i = 0; i < discipleCount; i++)
        {
            GameObject newSlot = Instantiate(slotPrefab, contentTransform);

            Vector3 pos = newSlot.transform.localPosition;
            pos.z = 0;
            newSlot.transform.localPosition = pos;
            newSlot.transform.localScale = Vector3.one;

            // 데이터 입력
            DiscipleSlot slotScript = newSlot.GetComponent<DiscipleSlot>();
            slotScript.Setup();
        }
    }
}