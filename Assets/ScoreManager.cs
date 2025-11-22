using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;  // TextMeshProUGUI를 사용하기 위해 필요

// 점수를 관리하는 매니저 스크립트
public class ScoreManager : MonoBehaviour
{  
  
    [SerializeField] private TextMeshProUGUI score; 
    [SerializeField] private GameObject gameOverUI;

    // 실제 점수 값을 저장하는 변수 (코드 내부에서만 사용)
    private int count; 

    // 게임 시작 시 실행되는 함수
    void Start()
    {
        count = 0;           // 점수를 0으로 초기화
        score.text = "0";    // 화면에 표시되는 텍스트도 0으로 설정
    }

    // 외부에서 호출해 점수를 증가시키는 함수
    public void IncScore()
    {
        count += 1;                      // 실제 점수 1 증가
        score.text = count.ToString();   // UI 텍스트 업데이트
    }
    public void GameOver()
    {
        gameOverUI.SetActive(true);
    }
}
