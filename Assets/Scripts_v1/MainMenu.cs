using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [Header("References")]

    [SerializeField] Canvas editorCanvas;
    [SerializeField] Navigator navigator;

    [Header("Composants")]

    [SerializeField] TMP_InputField newProjectNameInput;
    [SerializeField] TMP_Dropdown projectsDropdown;
    [SerializeField] TMP_Text versionLabel;

    FlashleData data;

    string savePath;

    void Awake()
    {
        savePath = Application.persistentDataPath + "/flashledata.json";
    }

    void Start()
    {
        // affichage du menu
        gameObject.GetComponent<Canvas>().enabled = true;
        LoadData();

        versionLabel.text = "Version : " + Application.version;
    }

    void LoadData()
    {
        // chargement de la save
        if (File.Exists(savePath))
        {
            string fileContent = File.ReadAllText(savePath);
            data = JsonUtility.FromJson<FlashleData>(fileContent);

            // creations des options du menu déroulant pour les fonts données en paramètre
            List<TMP_Dropdown.OptionData> options = new List<TMP_Dropdown.OptionData>();

            foreach (Project project in data.projects)
            {
                options.Add(new TMP_Dropdown.OptionData(project.name));
            }

            projectsDropdown.ClearOptions();
            projectsDropdown.AddOptions(options);
        }
        else
        {
            data = new FlashleData();
            SaveData();
        }
    }

    void SaveData()
    {
        string jsonData = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, jsonData);
    }

    public void LoadProject()
    {
        navigator.StartFromMenu(data.projects[projectsDropdown.value], projectsDropdown.value, false);

        // hide canvas
        gameObject.GetComponent<Canvas>().enabled = false;
    }

    public void DeleteProject()
    {
        data.projects.RemoveAt(projectsDropdown.value);
        SaveData();
        LoadData();
    }

    public void NewProject()
    {
        string newProjectName = newProjectNameInput.text;

        if (newProjectName != "")
        {
            data.projects.Add(new Project(newProjectName));
        }

        navigator.StartFromMenu(data.projects[data.projects.Count - 1], data.projects.Count - 1, true);

        // hide canvas
        gameObject.GetComponent<Canvas>().enabled = false;
    }

    public void SaveProject(List<Slide> slides, int id)
    {
        data.projects[id].slides = slides;
        SaveData();
    }

    public void Quit()
    {
        Application.Quit();
    }
}
