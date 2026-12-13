using UnityEngine;

public class QuestionMarkIndicator : MonoBehaviour
{
    [SerializeField] private Transform carTarget;
    [SerializeField] private Vector3 aboveCarOffset = new Vector3(0f, 2.5f, 0f);

    [SerializeField] private GameObject stage1Object;
    [SerializeField] private Animator stage1Animator;
    [SerializeField] private float stage1AnimSpeed = 1f;

    [SerializeField] private GameObject stage2Object;
    [SerializeField] private Animator stage2Animator;
    [SerializeField] private float stage2AnimSpeed = 1f;

    private int currentStage = -1;

    private void Awake()
    {
        if (stage1Animator == null && stage1Object != null)
        {
            stage1Animator = stage1Object.GetComponent<Animator>();
        }

        if (stage2Animator == null && stage2Object != null)
        {
            stage2Animator = stage2Object.GetComponent<Animator>();
        }

        SetStage(0);
    }

    private void LateUpdate()
    {
        UpdatePositions();
    }

    public void SetStage(int stage)
    {
        if (stage == currentStage) return;
        currentStage = stage;

        bool isStage1 = (currentStage == 1);
        bool isStage2 = (currentStage == 2);

        if (stage1Object != null)
        {
            stage1Object.SetActive(isStage1);
        }

        if (stage2Object != null)
        {
            stage2Object.SetActive(isStage2);
        }

        UpdatePositions();

        if (isStage1 && stage1Animator != null)
        {
            stage1Animator.speed = stage1AnimSpeed;
            stage1Animator.Play(0, 0, 0f);
        }
        else if (isStage2 && stage2Animator != null)
        {
            stage2Animator.speed = stage2AnimSpeed;
            stage2Animator.Play(0, 0, 0f);
        }
    }

    private void UpdatePositions()
    {
        if (carTarget == null || currentStage <= 0) return;

        Vector3 targetPos = carTarget.position + aboveCarOffset;
        transform.position = targetPos;

        if (currentStage == 1 && stage1Object != null)
        {
            stage1Object.transform.position = targetPos;
        }
        else if (currentStage == 2 && stage2Object != null)
        {
            stage2Object.transform.position = targetPos;
        }
    }
}