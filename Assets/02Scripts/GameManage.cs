using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameManage : MonoBehaviour
{
    public static GameManage Instance;

    [Header("캐릭터 오브젝트 연결")] 
    public GameObject playerModel_Lv1;  // 기존 플레이어
    public GameObject playerModel_Lv10; // 레벨 10 달성 시 보여줄 플레이어
    public GameObject playerModel_Lv20; // 레벨 20 달성 시 보여줄 플레이어


    [Header("UI 연결")]
    public Image expBarImage;
    public TMP_Text levelText;
    public TMP_Text awakeningText;

    [Header("팝업창 연결")]
    public GameObject upgradePopup;

    [Header("레벨 시스템 설정")]
    public int level = 1;           // 현재 레벨
    public float currentExp = 0;    // 현재 경험치
    public float maxExp = 100;      // 레벨업에 필요한 경험치 (초기값 100)
    public float expPerClick = 10;  // 클릭당 얻는 경험치
    public float expGrowthFactor = 1.2f;     // 레벨업 시 경험치 통이 커지는 비율 (1.2f는 20% 증가를 의미)

    [Header("강화(Upgrade) UI 연결")] // [추가] 강화 관련 UI
    public TMP_Text swordLevelText;      // 검 레벨 텍스트
    public TMP_Text goldText;            // 골드 표시 텍스트
    public Text probabilityText;     // 강화 확률 텍스트
    public TMP_Text upgradeCostText;     // 강화할 때 소모되는 골드

    [Header("강화 & 골드 시스템 설정")] // [추가] 변수들
    public int swordLevel = 1;           // 현재 검 레벨
    public int gold = 0;                 // 현재 골드
    public int upgradeCost = 100;        // 강화 비용
    public float upgradeProbability = 90.0f; // 강화 성공 확률 (초기 90%)

    [Header("문하생 시스템 설정")]
    public int goldPerDisciple = 20;    // 문하생 1명당 1초에 벌어오는 골드
    public float collectionInterval = 1.0f; // 돈 버는 간격 (1초)
    public int maxDiscipleCount = 100;

    [Header("각성(Awakening) 시스템")]
    public int awakeningCount = 0;

    [Header("데미지 효과 연결")] 
    public GameObject damageTextPrefab;
    public Transform damageSpawnPoint;

    [Header("깨달음 확률")]
    [Range(0, 100)]
    public float awakeningChance = 0.1f;

    [Header("사운드 연결")] // [추가됨] 오디오 관련 변수
    public AudioSource audioSource; 
    public AudioClip clickSound;

    [Header("이펙트 연결")] 
    public GameObject clickEffectPrefab; // 클릭 이펙트 프리팹

    void Start()
    {
        UpdateExpUI();
        UpdateLevelUI();
        UpdateAwakeningUI();
        UpdateUpgradeUI();
        UpdateCharacterModel();
        StartCoroutine(AutoGoldRoutine());
    }

    void Update()
    {
        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Input.GetMouseButtonDown(0))
        {
            GainExp();
            TryAwakening();
            ShowDamageText();

            if (audioSource != null && clickSound != null)
            {
                audioSource.PlayOneShot(clickSound);
            }

            ShowClickEffect();
        }
        if (Input.GetKeyDown(KeyCode.G))
        {
            AddGold(1000);
            Debug.Log("테스트 골드 충전 완료!");
        }
    }
    //캐릭터 외형 교체
    void UpdateCharacterModel()
    {
        if (level >= 20)
        {
            if (playerModel_Lv1 != null) playerModel_Lv1.SetActive(false);
            if (playerModel_Lv10 != null) playerModel_Lv10.SetActive(false);
            if (playerModel_Lv20 != null) playerModel_Lv20.SetActive(true);
        }
        else if (level >= 10)
        {
            if (playerModel_Lv1 != null) playerModel_Lv1.SetActive(false);
            if (playerModel_Lv10 != null) playerModel_Lv10.SetActive(true);
            if (playerModel_Lv20 != null) playerModel_Lv20.SetActive(false);
        }
        else
        {
            if (playerModel_Lv1 != null) playerModel_Lv1.SetActive(true);
            if (playerModel_Lv10 != null) playerModel_Lv10.SetActive(false);
            if (playerModel_Lv20 != null) playerModel_Lv20.SetActive(false);
        }
    }

    //각성 확률 계산 함수
    void TryAwakening()
    {
        // 0.0 ~ 100.0 사이의 랜덤 숫자를 뽑아서 설정한 확률(0.1)보다 작으면 성공
        float randomValue = Random.Range(0f, 100f);

        if (randomValue < awakeningChance)
        {
            awakeningCount++; // 횟수 증가
            UpdateAwakeningUI(); // UI 갱신
            Debug.Log("<color=red><b>각성 성공! (Awakening Triggered)</b></color>");
        }
    }

    //데미지 텍스트 생성 함수
    void ShowDamageText()
    {
        if (damageTextPrefab != null && damageSpawnPoint != null)
        {
            StartCoroutine(SpawnDamageRoutine(expPerClick));
        }
    }

    IEnumerator SpawnDamageRoutine(float damageAmount)
    {
        // 0.4초 동안 대기
        yield return new WaitForSeconds(0.4f);

        // 대기 후 실행되는 생성 로직
        if (damageTextPrefab != null && damageSpawnPoint != null)
        {
            // 1. 프리팹 생성
            GameObject hudText = Instantiate(damageTextPrefab, damageSpawnPoint.position, Quaternion.identity);

            // 2. 전달받은 데미지 수치 적용
            hudText.GetComponent<Damage>().SetDamage(damageAmount);
        }
    }

    // 경험치 획득 함수 (버튼 연결용)
    public void GainExp()
    {
        currentExp += expPerClick;

        // 경험치가 꽉 찼는지 확인
        if (currentExp >= maxExp)
        {
            LevelUp();
        }

        UpdateExpUI();
    }

    // 외부에서 이 함수를 부르면 골드가 오르고 UI도 갱신됨
    public void AddGold(int amount)
    {
        gold += amount;
        UpdateUpgradeUI(); // 돈이 들어왔으니 화면 갱신
    }

    // 레벨업 처리 함수
    void LevelUp()
    {
        level++; // 레벨 증가

        // 남은 경험치는 다음 레벨로 이월 (선택사항)
        // 만약 이월 없이 0으로 만드려면: currentExp = 0;
        currentExp = currentExp - maxExp;

        // 경험치 통 크기 증가 (요구사항: 레벨이 높을수록 커짐)
        maxExp = maxExp * expGrowthFactor;

        UpdateLevelUI();        // 높아진 레벨을 반영
        // (옵션) 혹시 이월된 경험치가 늘어난 통보다도 클 경우 반복 레벨업 처리
        // while(currentExp >= maxExp) { ... } 로 처리 가능하나 여기선 생략

        UpdateCharacterModel();
    }

    public void OnClickUpgrade()
    {
        if (gold >= upgradeCost)
        {
            gold -= upgradeCost;

            if (Random.Range(0f, 100f) < upgradeProbability)
            {
                swordLevel++;

                // [추가됨] 검 레벨이 오르면 클릭 당 경험치도 5씩 증가!
                // (원하는 수치만큼 조절하세요. 예: += 10, += 2 등)
                expPerClick += 5;

                Debug.Log("강화 성공! 데미지가 " + expPerClick + "로 증가");

                upgradeCost += 100;
                upgradeProbability -= 5f;
                if (upgradeProbability < 5f) upgradeProbability = 5f;
            }
            else
            {
                Debug.Log("강화 실패...");
            }

            UpdateUpgradeUI();
        }
        else
        {
            Debug.Log("골드가 부족합니다!");
        }
    }

    // UI 갱신 함수
    void UpdateExpUI()
    {
        if (expBarImage != null)
        {
            // 현재 경험치 / 최대 경험치 = 0.0 ~ 1.0 사이의 비율
            expBarImage.fillAmount = currentExp / maxExp;
        }
    }
    void UpdateLevelUI()
    {
        if (levelText != null)
        {
            levelText.text = level.ToString();
        }
    }

    void UpdateAwakeningUI()
    {
        if (awakeningText != null)
        {
            awakeningText.text = awakeningCount.ToString();
        }
    }

    // 3. UI 갱신 (텍스트 형식 맞춤)
    void UpdateUpgradeUI()
    {
        if (swordLevelText != null)
            swordLevelText.text = swordLevel.ToString();

        if (goldText != null)
            goldText.text = gold.ToString();

        if (probabilityText != null)
            probabilityText.text = upgradeProbability.ToString("F1") + "%"; // F1은 소수점 1자리

        if (upgradeCostText != null)
            upgradeCostText.text = upgradeCost.ToString();
    }

    // 스킬북 구매
    public bool TryBuySkill(int goldCost, int awakeningCost)
    {
        // 1. 자원이 충분한지 확인
        if (gold >= goldCost && awakeningCount >= awakeningCost)
        {
            // 2. 자원 차감
            gold -= goldCost;
            awakeningCount -= awakeningCost;

            // 3. UI 갱신 (돈과 깨달음이 줄어들었으므로)
            UpdateUpgradeUI();
            UpdateAwakeningUI();

            Debug.Log("스킬 구매 성공!");
            return true; // 구매 성공 알림
        }
        else
        {
            Debug.Log("자원(골드 또는 깨달음)이 부족합니다.");
            return false; // 구매 실패 알림
        }
    }

    public int GetDiscipleCount()
    {
        if (level < 10) return 0;

        int count = level - 9;

        // 최대 인원 제한
        if (count > maxDiscipleCount) count = maxDiscipleCount;

        return count;
    }

    // 마우스 위치에 이펙트 생성 함수
    void ShowClickEffect()
    {
        if (clickEffectPrefab != null)
        {
            // 1. 마우스의 화면상 좌표(픽셀)를 게임 월드 좌표로 변환
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            // 2. 2D 게임이므로 Z축을 0으로 고정 (카메라 앞에 오도록)
            mousePos.z = 0;

            // 3. 이펙트 생성
            Instantiate(clickEffectPrefab, mousePos, Quaternion.identity);
        }
    }

    // 매초 골드를 버는 코루틴
    IEnumerator AutoGoldRoutine()
    {
        while (true) 
        {
            yield return new WaitForSeconds(collectionInterval);

            // 현재 문하생 수 계산
            int count = GetDiscipleCount();

            if (count > 0)
            {
                // 벌어들일 골드 = 문하생 수 * 1인당 수입
                int income = count * goldPerDisciple;

                // 골드 추가 (UI 갱신 포함된 함수 사용)
                AddGold(income);

            }
        }
    }
}