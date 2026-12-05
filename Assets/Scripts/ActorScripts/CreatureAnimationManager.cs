using System.Collections;
using UnityEngine;

public enum animationDirection
{
    North,
    South,
    East,
    West,
    Null
}

public class CreatureAnimationManager : MonoBehaviour
{
    bool hasWalking = false;
    bool hasReady = false;
    public Animator anim;
    public bool WalkingN = false;
    public bool WalkingE = false;
    public bool WalkingS = false;
    public bool WalkingW = false;
    public bool ReadyAttack = false;

    void Start()
    {
        anim = GetComponent<Animator>();
        foreach(AnimatorControllerParameter param in anim.parameters)
        {
            if(param.type == AnimatorControllerParameterType.Bool && param.name.Contains("Walking"))
            {
                hasWalking = true;
                break;
            }
        }
        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Bool && param.name.Contains("Ready"))
            {
                hasReady = true;
                break;
            }
        }
    }
    void Update()
    {
        // here, we just make sure the bools of the animation match the bools of the script
        if( hasWalking )
        {
            anim.SetBool("WalkingN", WalkingN);
            anim.SetBool("WalkingE", WalkingE);
            anim.SetBool("WalkingS", WalkingS);
            anim.SetBool("WalkingW", WalkingW);
        }
    }

    public void Ready()
    {
        anim.SetBool("Ready", true);
    }

    public void Attack(animationDirection direction = animationDirection.Null)
    {
        switch(direction)
        {
            case animationDirection.North:
                anim.SetTrigger("AttackN");
                break;
            case animationDirection.East:
                anim.SetTrigger("AttackE");
                break;
            case animationDirection.South:
                anim.SetTrigger("AttackS");
                break;
            case animationDirection.West:
                anim.SetTrigger("AttackW");
                break;
            default:
                anim.SetTrigger("Attack");
                break;
        }
        if( hasReady )
        {
            anim.SetBool("Ready", false);
        }
    }

    public void Damage(animationDirection direction = animationDirection.Null)
    {
        switch (direction)
        {
            case animationDirection.North:
                anim.SetTrigger("DamageN");
                break;
            case animationDirection.East:
                anim.SetTrigger("DamageE");
                break;
            case animationDirection.South:
                anim.SetTrigger("DamageS");
                break;
            case animationDirection.West:
                anim.SetTrigger("DamageW");
                break;
            default:
                anim.SetTrigger("Damage");
                break;
        }
        if( hasReady )
        {
            anim.ResetTrigger("Attack");
        }
    }
    public void Healing()
    {
        anim.SetTrigger("Healing");
    }
    public void Defeat()
    {
        anim.SetTrigger("Defeat");
    }
}
