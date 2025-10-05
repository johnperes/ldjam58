using System.Collections;
using UnityEngine;

public class Trap : MonoBehaviour
{
    bool triggered = false;
    Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (!triggered && Mathf.Abs(transform.position.x - PlayerController.Instance.gameObject.transform.position.x) < 0.2f)
        {
            triggered = true;
            StartCoroutine(Trigger());
        }
    }

    private IEnumerator Trigger()
    {
        yield return new WaitForSeconds(.5f);
        animator.SetTrigger("trap");
        StartCoroutine(Arm());
    }

    private IEnumerator Arm()
    {
        yield return new WaitForSeconds(2f);
        animator.SetTrigger("arm");
        triggered = false;
    }
}
