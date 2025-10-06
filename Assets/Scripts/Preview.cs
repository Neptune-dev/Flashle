using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Preview : MonoBehaviour
{
    [Header("Composants")]

    [SerializeField] TMP_Text wordText;
    [SerializeField] Image background;

    public void UptadePreview(Slide slide)
    {
        //mise à jour du fond
        background.color = slide.backgroundColor;

        //mise à jour du mot
        wordText.text = slide.word;
        wordText.fontSize = slide.size;
        wordText.color = slide.color;
        wordText.font = slide.font;
    }
}
