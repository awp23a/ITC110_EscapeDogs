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
    public Animator anim;
    public bool WalkingN = false;
    public bool WalkingE = false;
    public bool WalkingS = false;
    public bool WalkingW = false;
    public bool ReadyAttack = false;

    void Start()
    {
        anim = GetComponent<Animator>();
    }
    void Update()
    {
        // here, we just make sure the bools of the animation match the bools of the script
        anim.SetBool("WalkingN", WalkingN);
        anim.SetBool("WalkingE", WalkingE);
        anim.SetBool("WalkingS", WalkingS);
        anim.SetBool("WalkingW", WalkingW);
    }

    public void Attack(animationDirection direction)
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
    }

    public void Damage(animationDirection direction)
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
