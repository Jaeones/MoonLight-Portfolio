using UnityEngine;
using UnityEngine.EventSystems;

public class Attack : MonoBehaviour
{

    Animator animator;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {

            if (EventSystem.current.IsPointerOverGameObject() == false)
            {
                animator.SetTrigger("Click");
            }
            else
            {
                // 3. UI가 막고 있는지 확인
            }
        }
    }
}
