using System;
using UnityEngine;



public class PlayerController : MonoBehaviour
{
    public float attack1Damage;
    public float attack2Damage;

    public bool isAttacking;

    public Transform AttackVFXTransform;
    public Animator anim;
    public EnemyController enemy;

    public void OnAttack1ButtonPressed()
    {
        isAttacking = true;
        anim.Play("Attack1");
    }
    public void OnAttack2ButtonPressed()
    {
        isAttacking = true;
        anim.Play("Attack2");
    }
    public void ReturnToIdle()
    {
        isAttacking = false;
        anim.Play("Idle");
    }
    public void DamageEnemy(float damage)
    {
        enemy.Hurt(damage);
    }
    public void SpawnVFX(GameObject VFX)
    {
        Instantiate(VFX, AttackVFXTransform.position, Quaternion.identity);
    }
}
