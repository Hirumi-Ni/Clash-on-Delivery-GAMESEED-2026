using DG.Tweening;
using UnityEngine;
using UnityEngine.Splines;

public class TrailAnimate : MonoBehaviour
{
    [SerializeField] private SplineAnimate splineAnimate;
    private SplineContainer splineContainer;
    private Tween splineTween;
    private int duration;
    private bool isReturning;

    void Awake()
    {
        splineContainer = GetComponentInChildren<SplineContainer>();
    }

    void OnEnable()
    {
        EventHandler.OnStartReturnToHub += ReturnHub;
        EventHandler.OnTimerPausedEvent += PauseTrail;
        EventHandler.OnTimerResumedEvent += ResumeTrail;
    }

    void OnDisable()
    {
        EventHandler.OnStartReturnToHub -= ReturnHub;
        EventHandler.OnTimerPausedEvent -= PauseTrail;
        EventHandler.OnTimerResumedEvent -= ResumeTrail;
    }

    public void SetupTrail(int splineDuration)
    {
        duration = splineDuration/10;
        splineAnimate.NormalizedTime = 0f;
        splineAnimate.Duration = duration;

        if (splineTween != null) splineTween.Kill();
        splineTween = DOTween.To(() => splineAnimate.NormalizedTime, x => splineAnimate.NormalizedTime = x, 1f, duration).SetEase(Ease.Linear).SetAutoKill(false).SetUpdate(false);
        PlayForward();
    }
    
    public void ReturnHub(int _)
    {
        PlayBackward();
    }

    [ContextMenu("AnimateForward")]
    public void PlayForward()
    {
        splineTween.PlayForward();
    }

    [ContextMenu("AnimateBackward")]
    public void PlayBackward()
    {
        if (isReturning) return;
        
        isReturning = true;

        splineTween.OnComplete(() => Destroy(gameObject)).PlayBackwards();
    }

    [ContextMenu("Pause Trail Animation")]
    public void PauseTrail()
    {
        if (splineTween != null && splineTween.IsActive()) splineTween.Pause();
    }

    [ContextMenu("Resume Trail Animation")]
    public void ResumeTrail()
    {
        if (splineTween != null && splineTween.IsActive()) splineTween.Play();
    }

    public Vector3 GetPointRoad(float time)
    {
        return splineContainer.EvaluatePosition(time);
    }
}