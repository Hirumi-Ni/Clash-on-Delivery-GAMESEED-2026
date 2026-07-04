using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using UnityEngine;

public class GameEventManager : MonoBehaviour
{
    public static GameEventManager instance;

    public List<SOGameEvents> eventData = new();
    public GameObject eventTemplatePrefab;
    public GameObject eventTemplateCanvasParent;

    private Vector3 eventIndicatorPos;

    void Awake()
    {
        if (instance == null) instance = this;
    }
    
    public void RandomEventTrigger(int percentage, float travelTime, float _, Vector3 eventSpawnPosition)
    {
        if (eventData.Count <= 0) return;
        eventIndicatorPos = eventSpawnPosition;
        float eventEncounterTime = travelTime * .5f;
        StartCoroutine(DelayEventPopup(percentage, eventEncounterTime));
    }

    private IEnumerator DelayEventPopup(int percentage, float eventEncounterTime)
    {
        yield return new WaitForSeconds(eventEncounterTime); //ntar ku atur atur lagi
        
        percentage = Mathf.Clamp(percentage, 0, 100);
        int chance = Random.Range(0, 100);

        if (chance < percentage) SelectRandomEventData();
    }

    [ContextMenu("Spawn Random Event")]
    public void SelectRandomEventData()
    {
        int index = Random.Range(0, eventData.Count);
        SOGameEvents selectedEvent = eventData[index];
        eventData.RemoveAt(index);
        SpawnEvent(selectedEvent, false, eventIndicatorPos);
    }

    public void SpawnEvent(SOGameEvents eventData, bool isFixedEvent, Vector3 worldPosition)
    {
        GameObject eventInstantiated = Instantiate(eventTemplatePrefab, eventTemplateCanvasParent.transform, false);

        //Vector3 spawnPosition = isFixedEvent ? addressLocation : .5f;

        //RectTransform eventIndicator = eventInstantiated.transform.GetChild(0).GetComponent<RectTransform>();
        //RectTransform eventModal = eventInstantiated.transform.GetChild(1).GetComponent<RectTransform>();

        Transform eventIndicator = eventInstantiated.transform.GetChild(0);
        Transform eventModal = eventInstantiated.transform.GetChild(1);

        Vector2 screenPos = Camera.main.WorldToScreenPoint(worldPosition);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(eventTemplateCanvasParent.GetComponent<RectTransform>(), screenPos, null, out Vector2 canvasPoint);
        
        Debug.Log($"Event Indicator World Pos {worldPosition}");
        Debug.Log($"Event Indicator Canvas Pos {screenPos}");

        //if (isFixedEvent) eventIndicator.localPosition = worldPosition;
        //else eventIndicator.localPosition = eventIndicatorPos;

        if (eventIndicator != null && eventModal != null)
        {
            if (!isFixedEvent) eventIndicator.localPosition = canvasPoint; // Set posisi child sesuai data dari SOAddress
            else eventIndicator.localPosition = worldPosition + new Vector3(0, 50f, 0);

            eventModal.localPosition = Vector3.zero; // Set posisi child sesuai data dari SOAddress
            PopUpTween(eventIndicator.gameObject);
        }
        else
        {
            Debug.LogError("[PaketSpawner] Prefab tidak memiliki child untuk pin point!");
        }

        //eventIndicator.anchoredPosition = canvasPoint;
        //eventModal.anchoredPosition = Vector2.zero;

        EventUIScript eventUI = eventInstantiated.GetComponent<EventUIScript>();
        GameEventController eventController = eventInstantiated.GetComponent<GameEventController>();

        if (eventUI == null || eventController == null) 
        { 
            Debug.Log("[GameEventManager] Event UI Script and Controller not found");
            Destroy(eventInstantiated);
            return; 
        }

        AudioManager.instance.PlayAudio(SoundType.Random_Event);
        EventHandler.WhenTimerPausedEvent();

        eventUI.SetupEvent(eventData, eventController);
    }

    private void PopUpTween(GameObject target)
    {
        RectTransform rect = target.GetComponent<RectTransform>();
        target.SetActive(true);

        rect.DOKill();
        rect.localScale = Vector3.zero;

        Sequence seq = DOTween.Sequence();

        seq.Append(rect.DOScale(1.3f, 0.25f).SetEase(Ease.OutBack));
        seq.Append(rect.DOScale(1f, 0.15f).SetEase(Ease.OutQuad));
        seq.SetLink(gameObject);
    }
}
