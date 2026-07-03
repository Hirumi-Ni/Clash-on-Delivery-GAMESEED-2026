using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;
using Sirenix.OdinInspector;

public class EmotionUIScript : MonoBehaviour
{
    [ListDrawerSettings(NumberOfItemsPerPage = 6)]
    [SerializeField] Sprite[] emotionSprite = new Sprite[6]; //0 neutral, 1 confident, 2 dizzy, 3 sad, 4 angry, 5 happy
    [ListDrawerSettings(NumberOfItemsPerPage = 6)]
    [SerializeField] string[] emotionText = new string[6]; //0 neutral, 1 confident, 2 dizzy, 3 sad, 4 angry, 5 happy
    [ListDrawerSettings(NumberOfItemsPerPage = 6)]
    [SerializeField] Color[] emotionColor = new Color[6];

    [SerializeField] TMP_Text emotionTextTemplate;
    [SerializeField] Image emotionSpriteTemplate;
    [SerializeField] Image emotionHudBackground;

    private Tween colorTween;

    private void OnEnable()
    {
        EventHandler.OnEmotionChanged += ChangeEmotionSprite;
    }

    private void OnDisable()
    {
        EventHandler.OnEmotionChanged -= ChangeEmotionSprite;
    }

    private void ChangeEmotionSprite(PlayerEmotions currentEmotion)
    {
        int index = currentEmotion switch
        {
            PlayerEmotions.Neutral => 0,
            PlayerEmotions.Confident => 1,
            PlayerEmotions.Dizzy => 2,
            PlayerEmotions.Sad => 3,
            PlayerEmotions.Angry => 4,
            PlayerEmotions.Happy => 5,
            _ => -1
        };

        if (index == -1) return;

        ChangeSpriteAndText(index);
    }

    private void ChangeSpriteAndText(int index)
    {
        if (emotionText[index] == null || emotionSprite[index] == null) return;

        emotionTextTemplate.text = emotionText[index];
        emotionSpriteTemplate.sprite = emotionSprite[index];

        if (emotionHudBackground != null && emotionColor.Length > index)
        {
            colorTween?.Kill();
            colorTween = emotionHudBackground.DOColor(emotionColor[index], .5f);
        }
    }
}
