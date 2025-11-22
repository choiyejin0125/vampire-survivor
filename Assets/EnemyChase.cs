using UnityEngine;

public class EnemyChase : MonoBehaviour
{
    private Transform playerTarget;      // 추적할 대상(플레이어)의 Transform
    public float followSpeed = 3f;       // 이동 속도
    public float rotationSpeed = 5f;     // 회전(고개 돌리기) 속도
    private Rigidbody enemyRb;           // 적의 Rigidbody 캐시

    void Start()
    {
        // 씬 전체에서 "Player" 태그를 가진 오브젝트를 찾아서 그 Transform만 저장
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            playerTarget = player.transform;

        // 내(적) 오브젝트의 Rigidbody 컴포넌트를 가져와 캐싱
        enemyRb = GetComponent<Rigidbody>();
    }

    // 물리 갱신에서 실행(리짓바디 이동은 FixedUpdate 권장)
    void FixedUpdate()
    {
        // 타겟이나 리짓바디가 없으면 아무것도 하지 않음
        if (playerTarget == null || enemyRb == null) return;

        // (Y축은 무시) 플레이어까지의 방향 벡터 계산 후 정규화해서 크기를 1로 맞춤
        Vector3 directionToTarget = playerTarget.position - transform.position;
        directionToTarget.y = 0f;
        directionToTarget.Normalize();

        if (directionToTarget != Vector3.zero)
        {
            // 바라봐야 할 회전값을 구하고, 현재 회전에서 그 값까지 부드럽게 보간(Slerp)
            Quaternion targetRotation = Quaternion.LookRotation(directionToTarget);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.fixedDeltaTime
            );

            // 전방 방향으로 이동 속도 벡터 계산 후 MovePosition으로 이동(물리 친화적 이동)
            Vector3 moveVelocity = transform.forward * followSpeed * Time.fixedDeltaTime;
            enemyRb.MovePosition(enemyRb.position + moveVelocity);
        }
    }
}

/*
[Quaternion & Slerp 간단 메모]
- 짐벌락(Gimbal Lock) 방지: 오일러 각 대신 쿼터니언을 쓰면 회전이 꼬이는 현상을 피할 수 있음.
- Quaternion.LookRotation: 어떤 방향을 "바라보는" 회전값 생성.
- Quaternion.Slerp(a, b, t): 회전을 a에서 b로 t만큼 부드럽게 보간(자연스러운 회전).
- Time.fixedDeltaTime: 물리 프레임 간격. 리짓바디 이동/회전은 FixedUpdate에서 이 값을 곱해 일관된 속도를 유지.
*/
