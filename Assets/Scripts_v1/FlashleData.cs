using System;
using System.Collections.Generic;

[Serializable]
public class FlashleData
{
    public List<Project> projects = new List<Project>();

    public FlashleData()
    {
        projects = new List<Project>();
    }
}
