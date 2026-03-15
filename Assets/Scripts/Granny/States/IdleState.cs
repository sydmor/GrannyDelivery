// Contributor: Michael Klein
using UnityEngine;

public class IdleState : IState
{
    public void Enter(StateContext context)
    {
        Animator anim = context.Anim;
        anim.SetBool("moving", false);
        context.SetData<float>("timer", 0);

        context.SetData<float>("targetIdleTime", DetermineIdleItem(
            context.GetData<float>("minIdleTime"),
            context.GetData<float>("maxIdleTime")
            ));
    }

    public void Exit(StateContext context)
    {

    }

    public void Tick(StateContext context)
    {
        float timer = context.GetData<float>("timer");
        timer += Time.deltaTime;

        float targetIdleTime = context.GetData<float>("targetIdleTime");
        context.SetData("timer", timer);
        
        if (timer >= targetIdleTime)
        {
            context.ChangeState("patrol");
        }
    }

    private float DetermineIdleItem(float minIdleTime, float maxIdleTime)
    {
        return Random.Range(minIdleTime, maxIdleTime);
    }
}