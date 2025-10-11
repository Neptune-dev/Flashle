using UnityEngine;
using TMPro;
using System;

[Serializable]
public class Slide
{
    public string word;
    public int size;

    public Color color;
    public Color backgroundColor;

    public TMP_FontAsset font;

    public int duration;

    public Slide(string word = "")
    {
        this.word = word;
        size = 36;
        color = Color.black;
        backgroundColor = Color.white;
        duration = 500;
    }
}
