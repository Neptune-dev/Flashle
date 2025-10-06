using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RunCanvas : MonoBehaviour
{
    [Header("Paramètres")]

    [SerializeField] TMP_FontAsset bufferFont;
    [SerializeField] int bufferSize = 80;

    [Header("Composants")]

    [SerializeField] Preview viewer;

    Slide bufferSlide = new Slide();

    Canvas canvas;

    void Start()
    {
        canvas = gameObject.GetComponent<Canvas>();
        canvas.enabled = false;
    }

    public IEnumerator Lauch(List<Slide> slides, Canvas editor)
    {
        // swap canvas
        editor.enabled = false;
        canvas.enabled = true;

        // préparation de la slide de buffer
        
        bufferSlide.backgroundColor = Color.black;
        bufferSlide.color = Color.white;
        bufferSlide.font = bufferFont;
        bufferSlide.size = bufferSize;

        //décompte
        for (int i = 3; i > 0; i--)
        {
            bufferSlide.word = i.ToString();
            viewer.UptadePreview(bufferSlide);
            yield return new WaitForSeconds(1);
        }

        // set black buffer
        bufferSlide.word = "";
        viewer.UptadePreview(bufferSlide);
        yield return new WaitForSeconds(1);

        // view each slide
        foreach (Slide slide in slides)
        {
            viewer.UptadePreview(slide);
            yield return new WaitForSeconds((float)slide.duration / 1000);

            // black transition
            viewer.UptadePreview(bufferSlide);
            yield return new WaitForSeconds(1);
        }
        
        // swap canvas
        editor.enabled = true;
        canvas.enabled = false;
    }
}
