using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private Transform playerTarget;      // 추적할 플레이어 Transform
    public float followSpeed = 3f;       // 이동 속도
    public float rotationSpeed = 5f;     // 회전 속도
    public float stopDistance = 2f;      // 이 거리 안으로 들어오면 멈춤

    private Rigidbody enemyRb;           // 적 Rigidbody
    private Animator enemyAnime;         // 적 Animator
    private bool isDead = false;         // 죽었는지 여부

    private void Start()
    {
        // 플레이어 찾기
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTarget = player.transform;
        }

        // 컴포넌트 캐싱
        enemyRb = GetComponent<Rigidbody>();
        enemyAnime = GetComponent<Animator>();
    }

    private void FixedUpdate()
    {
        // 죽었으면 더 이상 움직이거나 회전하지 않음, 리턴이 나옴 함수에서 바로 빠져나옴 
        if (isDead) return; 

        // 타겟이나 리짓바디 없으면 종료
        if (playerTarget == null || enemyRb == null) return;

        // 플레이어까지의 벡터
        Vector3 toTarget = playerTarget.position - transform.position;
        toTarget.y = 0f; // y는 무시 (수평면 상에서만 추적)
        float distance = toTarget.magnitude; // 벡터의 길이를 거리로 계산해줌 = .magnitude

        // 방향 벡터(정규화)
        Vector3 dir = toTarget.normalized;

        // 플레이어와 일정 거리 이상 떨어져 있으면 → 회전 + 이동 + 걷기 애니
        if (distance > stopDistance && dir != Vector3.zero)
        {
            // 회전 (부드럽게)
            Quaternion targetRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                rotationSpeed * Time.fixedDeltaTime
            );

            // 이동 (Rigidbody.MovePosition 사용)
            Vector3 moveVelocity = transform.forward * followSpeed * Time.fixedDeltaTime;
            enemyRb.MovePosition(enemyRb.position + moveVelocity);

            // 걷기 애니 ON
            if (enemyAnime != null)
            {
                enemyAnime.SetBool("isWalking", true);
            }
        }
        else
        {
            // 이동하지 않는 상태 → Idle 애니로 전환
            if (enemyAnime != null)
            {
                enemyAnime.SetBool("isWalking", false);
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        // 이미 죽은 상태면 추가 처리 안 함
        if (isDead) return;

        // 총알에 맞았을 때
        if (collision.collider.gameObject.CompareTag("Bullet"))
        {
            isDead = true;

            if (enemyAnime != null)
            {
                // 걷기 끄고 Death 트리거 발동
                enemyAnime.SetBool("isWalking", false);
                enemyAnime.SetTrigger("Death");
            }

            // 더 이상 물리/충돌로 밀리지 않게 하고 싶다면:
            if (enemyRb != null)
            {
                enemyRb.isKinematic = true; //키네마틱 = 중력 영향 안받음 
            }

            Collider col = GetComponent<Collider>(); //콜라이더 꺼줌, 안그럼 계속 충돌 판정남, 물론 2초후 없어지긴 하지만 
            if (col != null)
            {
                col.enabled = false;
            }

            GameObject manager = GameObject.Find("ScoreManager"); //스코어매니저 게임오브젝트 찾아라
            manager.GetComponent<ScoreManager>().IncScore(); //IncScore 함수 호출


            // 2초 후 적 오브젝트 삭제 (Death 애니 재생 시간 맞춰 조절)
            Destroy(gameObject, 2f);
        }
    }
}
