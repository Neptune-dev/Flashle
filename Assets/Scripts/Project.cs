using System;
using System.Collections.Generic;

[Serializable]
public class Project
{
    public string name;
    public List<Slide> slides = new List<Slide>();

    public Project(string name="project")
    {
        this.name = name;
    }
}
