using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Interupt : StateMachineBehaviour
{
    bool switchAnimation = false;
    string switchTo;

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float currentTime = stateInfo.normalizedTime;

        if (stateInfo.IsName("Opening") == !animator.GetBool("activated") && !switchAnimation)
        {
            switchAnimation = true;
            switchTo = stateInfo.IsName("Opening") ? "Closing" : "Opening";
        }

        if (switchAnimation && currentTime > 0.1 && currentTime < 0.9)
        {
            switchAnimation = false;
            animator.Play(switchTo, layerIndex, 1 - currentTime);
        }
    }

}
