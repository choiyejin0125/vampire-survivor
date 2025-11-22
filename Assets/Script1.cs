using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Script1 : MonoBehaviour
{
  
 
    // Start is called before the first frame update
    void Start()
    {
        Monster myMonster = new Monster("슬라임");

        myMonster.Attack();
        myMonster.Damage(30);
        myMonster.Heal(10);
        myMonster.HP();

    }

    //클래스 = 비슷한 속성, 특성, 멤버 변수,메서드
    //틀 

   

}

public class Monster
{
    private int hp = 100;
    private int power = 50;
    string name;

    public Monster(string name)
    {
        this.name = name;

    }

    public void Attack()
    {
       
        Debug.Log(name + "이(가) 공격했다! 공격력" + power);
    }

    public void Damage(int damage)
    {
        hp -= damage;
        Debug.Log(name + "이(가)" + damage + "피해를 입었다!");
    }

    public void Heal(int amount)
    {
        hp += amount;
        Debug.Log(name + "이(가)" + amount + "만큼 회복 했다!");
    }

    public void HP()
    {
        
        Debug.Log(name + "의 현재 체력은" + hp + "이다");
    }



   

}
