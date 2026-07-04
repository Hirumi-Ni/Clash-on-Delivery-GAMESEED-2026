using DG.Tweening;
using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EventUIScript : MonoBehaviour
{
    [Header("Event UI Component References")]
    [Header("Default Event")]
    [SerializeField] Image eventSprite;
    [SerializeField] TMP_Text eventTitle;
    [SerializeField] TMP_Text eventDescription;
    [SerializeField] TMP_Text[] eventTextOption;
    [SerializeField] GameObject[] eventGameobjectOption;

    [Header("Success Event")]
    [SerializeField] Image eventSuccessSprite;
    [SerializeField] TMP_Text eventSuccessDescription;
    [SerializeField] TMP_Text eventSuccessGainXpAmount;
    [SerializeField] TMP_Text eventGainCashAmount;

    [Header("Failed Event")]
    [SerializeField] Image eventFailedSprite;
    [SerializeField] TMP_Text eventFailedDescription;
    [SerializeField] TMP_Text eventFailedGainXpAmount;
    [SerializeField] TMP_Text eventLoseCashAmount;
    [SerializeField] TMP_Text eventTimePenalty;

    [Header("Event UI Template Prefab")]
    [SerializeField] GameObject eventModalPrefab;
    [SerializeField] GameObject eventNormalPrefab;
    [SerializeField] GameObject eventSuccessPrefab;
    [SerializeField] GameObject eventFailedPrefab;

    private SOGameEvents eventData;

    public void SetupEvent(SOGameEvents gameEvent, GameEventController eventController)
    {
        eventData = gameEvent;

        //event normal
        eventSprite.sprite = gameEvent.eventImage;
        eventTitle.text = gameEvent.eventTitle;
        eventDescription.text = gameEvent.eventDescription;
        SetupOptions(gameEvent, eventController); //ngeset opsinya

        //event berhasil
        eventSuccessSprite.sprite = gameEvent.eventSuccessSprite;
        eventSuccessDescription.text = gameEvent.eventSuccessDescription;
        eventSuccessGainXpAmount.text = gameEvent.eventSuccessGainXpAmount.ToString("'+'# 'Exp'");
        eventGainCashAmount.text = $"+{gameEvent.eventGainCashAmount.ToString("C", new CultureInfo("id-ID"))}";

        //event gagal
        eventFailedSprite.sprite = gameEvent.eventFailedSprite;
        eventFailedDescription.text = gameEvent.eventFailedDescription;
        eventFailedGainXpAmount.text = gameEvent.eventFailGainXpAmount.ToString("'+'# 'Exp'");
        eventLoseCashAmount.text = $"-{gameEvent.eventLoseCashAmount.ToString("C", new CultureInfo("id-ID"))}";
        eventTimePenalty.text = $"{gameEvent.eventFailTimePenaltyMinutes} minutes wasted!";
    }

    public void SetupOptions(SOGameEvents eventData, GameEventController eventController)
    {
        for (int i = 0; i < eventTextOption.Length; i++)
        {
            if (i < eventData.eventOptions.Length)
            {
                eventTextOption[i].gameObject.SetActive(true);
                eventGameobjectOption[i].SetActive(true);

                SOGameEvents.EventOption currentOption = eventData.eventOptions[i];
                Button btn = eventGameobjectOption[i].GetComponent<Button>();
                btn.onClick.RemoveAllListeners();

                TMP_Text currentText = eventTextOption[i];

                switch (currentOption.optionType)
                {
                    case OptionType.StatCheck:
                        int percentage = eventController.CalculateStatsPercentage(currentOption.eventStatsNeeded);
                        eventTextOption[i].text = $"{currentOption.eventTextOption}";
                        btn.onClick.AddListener(() => CheckOptionSuccess(currentOption, eventController, eventData));
                        break;
                    case OptionType.BayarDuit:
                        eventTextOption[i].text = $"{currentOption.eventTextOption} (-{currentOption.eventNominalCashOption.ToString("C", new CultureInfo("id-ID"))})";
                        btn.onClick.AddListener(() => PayMoneyOption(currentText, currentOption, eventData));
                        break;
                    case OptionType.AutoSuccess:
                        eventTextOption[i].text = currentOption.eventTextOption;
                        btn.onClick.AddListener(() => EventSuccessUI(false));
                        break;
                    case OptionType.AutoFail:
                        eventTextOption[i].text = currentOption.eventTextOption;
                        btn.onClick.AddListener(EventFailedUI);
                        break;
                }
            }
            else
            {
                eventTextOption[i].gameObject.SetActive(false);
                eventGameobjectOption[i].gameObject.SetActive(false);
            }
        }
    }

    public void CheckOptionSuccess(SOGameEvents.EventOption currentOption, GameEventController eventController, SOGameEvents eventData)
    {
        int percentage = eventController.CalculateStatsPercentage(currentOption.eventStatsNeeded);
        bool success = eventController.CalculateSuccessChance(percentage);
        Debug.Log(success);
        if (success) EventSuccessUI(false);
        else EventFailedUI();
    }

    public void PayMoneyOption(TMP_Text optionText, SOGameEvents.EventOption option, SOGameEvents eventData)
    {
        EconomyManager e = EconomyManager.Instance;
        if (e.CurrentMoney < option.eventNominalCashOption)
        {
            string originalText = optionText.text;
            optionText.text = "You don't have enough cash!";
            optionText.DOKill();
            DOVirtual.DelayedCall(1f, () => optionText.text = originalText);
            Debug.Log("[EventUIScript] Uang tidak mencukupi!");
            return;
        }
        e.SpendMoney(option.eventNominalCashOption);

        EventSuccessUI(true);
    }

    public void EventSuccessUI(bool SpendMoney) //gk tau dah dobel dobel tak biarain aja, soalnya yang dibawah juga dipake buat ngeclose modalnya
    {
        OpenUI(eventSuccessPrefab);
        CloseUI(eventNormalPrefab);

        if(SpendMoney)
        {
            eventGainCashAmount.text = "";
            EventHandler.WhenEventSuccess(eventData.eventSuccessGainXpAmount, 0);
        }
        else
        {
            EventHandler.WhenEventSuccess(eventData.eventSuccessGainXpAmount, eventData.eventGainCashAmount);
        }

        EmotionManager.instance.ChangeEmotion(eventData.eventSuccessMood);

        AudioManager.instance.PlayAudio(SoundType.Success);
    }

    public void EventFailedUI()
    {
        OpenUI(eventFailedPrefab);
        CloseUI(eventNormalPrefab);

        EventHandler.WhenEventSuccess(eventData.eventFailGainXpAmount, -1 * eventData.eventLoseCashAmount);

        if (eventData.eventFailTimePenaltyMinutes > 0)
        {
            TimeManager.Instance.AdvanceTime(eventData.eventFailTimePenaltyMinutes);
        }

        EmotionManager.instance.ChangeEmotion(eventData.eventFailedMood);

        AudioManager.instance.PlayAudio(SoundType.Fail);
    }

    public void OpenUI(GameObject eventModalUI)
    {
        if (eventModalUI == null) return;
        SlideUpTween(eventModalUI);
    }

    public void CloseUI(GameObject eventModalUI)
    {
        if (eventModalUI == null) return;
        SlideDownTween(eventModalUI);
    }

    public void ContinueEvent()//ditempel di button continue
    {
        Time.timeScale = 1f;
        EventHandler.WhenTimerResumedEvent();
        AudioManager.instance.PlayAudio(SoundType.Motor_Moving);
        Destroy(gameObject, .1f);
    }

    //pokok dibawah ini animasi/tween semua
    public void OpenModal()
    {
        SlideUpTween(eventNormalPrefab);
        Debug.Log("BUKAAA MODALLNYA");
    }
    
    private void SlideUpTween(GameObject target)
    {
        if (target == null) return;

        target.SetActive(true);

        RectTransform rect = target.GetComponent<RectTransform>();

        rect.DOKill();

        Vector2 targetPos = rect.anchoredPosition;

        rect.anchoredPosition = targetPos + Vector2.down * Screen.height;
        rect.DOAnchorPos(targetPos, 0.4f).SetEase(Ease.OutBack).SetLink(gameObject);
    }

    private void SlideDownTween(GameObject target, System.Action onComplete = null)
    {
        if (target == null) return;

        RectTransform rect = target.GetComponent<RectTransform>();

        rect.DOKill();

        Vector2 targetPos = rect.anchoredPosition;

        rect.DOAnchorPos(targetPos + Vector2.down * Screen.height, 0.35f).SetEase(Ease.InCubic).SetLink(gameObject).OnComplete(() =>
        {
            target.SetActive(false);
            onComplete?.Invoke();
        });
    }
}
