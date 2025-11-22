using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;

public class CameraMode : MonoBehaviour
{
    public GameObject player;                        // 플레이어 오브젝트 (Inspector에서 연결)
    public CinemachineFreeLook freeLookCamera;       // 시네머신 FreeLook 카메라

    private Camera mainCamera;                       // 메인 카메라 캐싱

    // 탑뷰 카메라 위치 오프셋 (플레이어 기준 위쪽)
    private Vector3 topViewOffset = new Vector3(0, 20, 0);

    private bool isTopView = false;                  // 현재 카메라 상태: true = 탑뷰, false = 3인칭

    // Start()는 게임 시작 시 한 번만 실행
    private void Start()
    {
        mainCamera = Camera.main;        // 메인 카메라 가져오기
        SwitchToThirdPerson();           // 시작할 때 3인칭 카메라로 설정
    }

    // Update()에서는 입력만 감지 (카메라 이동은 LateUpdate에서 처리)
    private void Update()
    {
        // 1번 키를 누르면 탑뷰 전환
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchToTopView();
        }

        // 2번 키를 누르면 3인칭 전환
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchToThirdPerson();
        }
    }

    // LateUpdate()는 모든 Update() 이후에 실행 → 플레이어가 움직인 뒤 카메라가 따라감
    private void LateUpdate()
    {
        // 플레이어가 없으면 더 이상 진행하지 않음 (안전 처리)
        if (player == null) return;

        // 탑뷰 모드일 때 카메라 위치와 회전을 계속 갱신
        if (isTopView)
        {
            // 플레이어 위쪽(topViewOffset)에서 바로 아래를 바라보게 설정
            mainCamera.transform.position = player.transform.position + topViewOffset;
            mainCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }
        // 3인칭 모드에서는 시네머신이 알아서 추적하므로 따로 제어하지 않음
    }

    // 탑뷰 전환 메서드
    private void SwitchToTopView()
    {
        isTopView = true;

        // FreeLook 카메라를 비활성화해서 직접 카메라 제어로 전환
        freeLookCamera.gameObject.SetActive(false);

        // 카메라를 즉시 탑뷰 위치로 이동 (전환 시 흔들림 방지)
        mainCamera.transform.position = player.transform.position + topViewOffset;
        mainCamera.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }

    // 3인칭 전환 메서드
    private void SwitchToThirdPerson()
    {
        isTopView = false;

        // FreeLook 카메라를 다시 활성화
        freeLookCamera.gameObject.SetActive(true);
    }
}


