using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;
using NUnit.Framework.Interfaces;
using UnityEngine.SceneManagement;


public class Navigator : MonoBehaviour
{
    [Header("Paramètres")]

    List<Slide> slides = new List<Slide>();
    int projectID;

    [SerializeField] int offset;

    int selection = -1;

    [Header("References")]

    [SerializeField] WordProperties wordProperties;
    [SerializeField] Preview preview;
    [SerializeField] GameObject thumbnailPrefab;
    [SerializeField] Canvas editorCanvas;
    [SerializeField] RunCanvas runCanvas;
    [SerializeField] MainMenu mainMenu;
    [SerializeField] TMP_Text projectName;

    [Header("Composants")]

    [SerializeField] RectTransform thumbnailSpawner;
    [SerializeField] RectTransform cursor;
    [SerializeField] RectTransform scrollViewport;


    List<GameObject> thumbnails = new List<GameObject>();

    void Start()
    {
        editorCanvas.enabled = false;
    }

    public void StartFromMenu(Project project, int id, bool isNew)
    {
        projectID = id;
        projectName.text = project.name;
        editorCanvas.enabled = true;

        if (!isNew)
        {
            slides = project.slides;
            selection = 0;
            Refresh(selection);
        }
        else
        {
            createSlide();
        }
    }

    void RenderThumbnails()
    {
        //reset des miniatures
        foreach (GameObject thumbnail in thumbnails)
        {
            Destroy(thumbnail);
        }

        thumbnails.Clear();

        //remplissage
        int id = 0;
        foreach (Slide slide in slides)
        {
            //calcul de l'offset
            int offS = offset; // todo

            //création et spawn de la thumbnail
            GameObject tn = Instantiate(thumbnailPrefab, new Vector2(thumbnailSpawner.position.x, thumbnailSpawner.position.y + id * offS), Quaternion.identity, scrollViewport);
            tn.name = "Slide n°" + id.ToString();
            tn.GetComponent<Preview>().UptadePreview(slide);
            tn.GetComponent<ThumbnailEventsHandler>().setID(id);
            tn.GetComponent<ThumbnailEventsHandler>().navigator = this;

            //enregistrement dans la liste des miniatures
            thumbnails.Add(tn);

            //déplacement du curseur (indicateur de la miniature séléctionnée)
            if (selection == id)
            {
                cursor.position = new Vector2(cursor.position.x, thumbnailSpawner.position.y + id * offset);
            }

            id++;
        }
    }

    public void UpdateNavigator(int id)
    {
        //save current slide
        slides[selection] = wordProperties.currentSlide;
        Refresh(id);
    }

    void Refresh(int id)
    {
        //goto clicked slide
        selection = id;
        wordProperties.loadProperties(slides[id]);

        //affichage
        RenderThumbnails();
    }

    public void createSlide()
    {
        Slide newSlide = new Slide();

        newSlide.word = wordProperties.defaultWord;
        newSlide.size = wordProperties.defaultSize;
        newSlide.font = wordProperties.availableFonts[0];
        newSlide.backgroundColor = wordProperties.defaultBackgroundColor;
        newSlide.color = wordProperties.defaultColor;

        slides.Add(newSlide);

        wordProperties.loadProperties(newSlide);

        selection = slides.Count - 1;

        //affichage
        UpdateNavigator(selection);
    }

    public void deleteSlide()
    {
        slides.Remove(slides[selection]);

        if (slides.Count == 0)
        {
            createSlide();
        }
        else
        {
            selection = 0;
            wordProperties.loadProperties(slides[0]);
            RenderThumbnails();
        }
    }

    public void Run()
    {
        SaveProject();
        StartCoroutine(runCanvas.Lauch(slides, editorCanvas));
    }

    public void SaveProject()
    {
        UpdateNavigator(selection);
        mainMenu.SaveProject(slides, projectID);
    }

    public void GoToMenu()
    {
        //save
        SaveProject();

        //reload the soft scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
