using DG.Tweening;
using System;
using TMPro;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Pengaturan Level")]
    [Tooltip("XP yang dibutuhkan untuk naik dari level 1 ke level 2.")]
    [SerializeField] private int baseXPRequirement = 100;

    [Tooltip("Tambahan XP yang dibutuhkan tiap kenaikan level")]
    [SerializeField] private int xpRequirementIncreasePerLevel = 50;

    [Tooltip("Berapa poin stat saat naik 1 level.")]
    [SerializeField] private int statPointsPerLevel = 1;

    [Header("debug di Inspector)")]
    [SerializeField] private int currentLevel = 1;
    [SerializeField] private int currentXP = 0;

    [Header("Text Modal")]
    [SerializeField] private GameObject levelPopUpPrefab;
    [SerializeField] private Transform popupCanvasParent;

    public int CurrentLevel => currentLevel;

    public int CurrentXP => currentXP;

    public int XPRequiredForNextLevel => baseXPRequirement + (currentLevel - 1) * xpRequirementIncreasePerLevel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        EventHandler.WhenXPChanged(currentXP, 0, XPRequiredForNextLevel);
        EventHandler.WhenLevelUp(currentLevel);
    }

    public void AddXP(int amount)
    {
        if (amount <= 0) return;

        currentXP += amount;

        while (currentXP >= XPRequiredForNextLevel)
        {
            currentXP -= XPRequiredForNextLevel;
            LevelUp();
        }

        EventHandler.WhenXPChanged(currentXP, amount, XPRequiredForNextLevel);
    }

    private void LevelUp()
    {
        currentLevel++;
        if (StatsManager.instance != null)
        {
            StatsManager.instance.AddPendingPoints(statPointsPerLevel);
        }

        AudioManager.instance.PlayAudio(SoundType.Upgrade);

        ShowPopUp();

        EventHandler.WhenLevelUp(currentLevel);
    }

    private void ShowPopUp()
    {
        GameObject popUpText = Instantiate(levelPopUpPrefab, popupCanvasParent);

        RectTransform rect = popUpText.GetComponent<RectTransform>();
        CanvasGroup canvas = popUpText.GetComponent<CanvasGroup>();

        canvas.alpha = 1f;

        Sequence seq = DOTween.Sequence();

        seq.Join(rect.DOAnchorPosY(120f, 1f).SetEase(Ease.OutQuad));
        seq.Join(canvas.DOFade(0f, 1f));
        seq.OnComplete(() => {Destroy(popUpText);});
    }
}

