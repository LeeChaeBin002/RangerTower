using UnityEngine;
using UnityEngine.InputSystem;

// WASD 이동 + 이동 모션만 담당 (Suriyun 컨트롤러의 "animation" int 사용)
public class M03Move : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] float walkSpeed = 2f;
    [SerializeField] float runSpeed = 5f;
    [SerializeField] float turnSpeed = 720f;

    const int IDLE = 13, WALK = 25, RUN = 20;
    static readonly int AnimParam = Animator.StringToHash("animation");
    int current = -1;

    void Awake()
    {
        if (!animator) animator = GetComponentInChildren<Animator>();
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        Vector3 dir = new Vector3(
            (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), 0,
            (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0)).normalized;

        bool run = kb.leftShiftKey.isPressed;

        if (dir != Vector3.zero)
        {
            transform.position += dir * (run ? runSpeed : walkSpeed) * Time.deltaTime;
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation, Quaternion.LookRotation(dir), turnSpeed * Time.deltaTime);
        }

        SetAnim(dir == Vector3.zero ? IDLE : run ? RUN : WALK);
    }

    void SetAnim(int value)
    {
        if (value == current) return; // 값이 바뀔 때만 전환
        current = value;
        animator.SetInteger(AnimParam, value);
    }
}
