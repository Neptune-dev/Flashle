using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class WordProperties : MonoBehaviour
{
    [Header("Paramètres")]

    public string defaultWord = "Parallélépipède";
    public int defaultSize = 36;
    public Color defaultColor = Color.black;
    public Color defaultBackgroundColor = Color.white;
    public int defaultDuration = 500;

    public List<TMP_FontAsset> availableFonts = new List<TMP_FontAsset>();


    [Header("References")]

    [SerializeField] Preview preview;


    [Header("Composants")]

    [SerializeField] TMP_InputField wordTextInput;
    [SerializeField] TMP_InputField wordSizeInput;
    [SerializeField] TMP_InputField durationInput;
    [SerializeField] TMP_Dropdown fontDropDown;

    public Slide currentSlide = new Slide();

    void Start()
    {
        // mise en place des placeholders par défaut
        wordTextInput.placeholder.GetComponent<TMP_Text>().text = defaultWord;
        wordSizeInput.placeholder.GetComponent<TMP_Text>().text = defaultSize.ToString();
        durationInput.placeholder.GetComponent<TMP_Text>().text = defaultDuration.ToString();

        // creations des options du menu déroulant pour les fonts données en paramètre
        List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();

        foreach (TMP_FontAsset font in availableFonts)
        {
            options.Add(new TMP_Dropdown.OptionData(font.name));
        }

        fontDropDown.AddOptions(options);
    }

    /*
    public void StartFromMenu()
    {
        // mise en place de la slide par défaut
        currentSlide.word = defaultWord;
        currentSlide.size = defaultSize;
        currentSlide.color = defaultColor;
        currentSlide.backgroundColor = defaultBackgroundColor;
        currentSlide.font = availableFonts[0];
        currentSlide.duration = defaultDuration;

        preview.UptadePreview(currentSlide);
    }
    */

    public void UpdateWordProperties()
    {
        string newWord = wordTextInput.text;

        if (newWord == "")
        {
            newWord = defaultWord;
        }

        currentSlide.word = newWord;

        preview.UptadePreview(currentSlide);
    }

    public void UpdateFontProperties()
    {
        TMP_FontAsset newFont = availableFonts[fontDropDown.value];

        currentSlide.font = newFont;

        preview.UptadePreview(currentSlide);
    }
    
    public void UpdateSizeProperties()
    {
        string newSizeInput = wordSizeInput.text;
        int newSize;

        if (newSizeInput != "")
        {
            newSize = int.Parse(newSizeInput);
        }
        else
        {
            newSize = defaultSize;
        }

        currentSlide.size = newSize;

        preview.UptadePreview(currentSlide);
    }

    public void UpdateColor(Color color, bool fond)
    {
        if (fond)
        {
            currentSlide.backgroundColor = color;
        }
        else
        {
            currentSlide.color = color;
        }

        preview.UptadePreview(currentSlide);
    }

    public void UpdateDuration()
    {
        string newDurationInput = durationInput.text;
        int newDuration;

        if (newDurationInput != "")
        {
            newDuration = int.Parse(newDurationInput);
        }
        else
        {
            newDuration = defaultDuration;
        }

        currentSlide.duration = newDuration;
    }

    public void loadProperties(Slide slide)
    {
        //load slide to current
        currentSlide = slide;

        // set font in editor
        int fontId = 0;
        int i = 0;

        foreach (TMP_FontAsset font in availableFonts)
        {
            if (font == currentSlide.font)
            {
                fontId = i;
            }
            i++;
        }

        fontDropDown.value = fontId;

        // set inputs
        wordTextInput.text = currentSlide.word;
        wordSizeInput.text = currentSlide.size.ToString();
        durationInput.text = currentSlide.duration.ToString();

        preview.UptadePreview(currentSlide);
    }
}
