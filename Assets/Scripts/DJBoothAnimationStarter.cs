using UnityEngine;

public class DJBoothAnimationStarter : MonoBehaviour
{
    [SerializeField] private Animator djBoothAnimator;
    [SerializeField] private string startTriggerName = "StartGame";
    [SerializeField] private bool playOnStart = false;

    private void Start()
    {
        if (playOnStart)
        {
            TriggerDJBoothAnimation();
        }
    }

    public void TriggerDJBoothAnimation()
    {
        if (djBoothAnimator == null) return;

        djBoothAnimator.ResetTrigger(startTriggerName);
        djBoothAnimator.SetTrigger(startTriggerName);
    }
}