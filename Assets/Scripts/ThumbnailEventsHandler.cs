using System;
using UnityEngine;

public class ThumbnailEventsHandler : MonoBehaviour
{
    [NonSerialized] public Navigator navigator;

    int id = -1;

    public void buttonCallBack()
    {
        Debug.Log("Clicked");
        navigator.UpdateNavigator(id);
    }

    public void setID(int id)
    {
        this.id = id;
    }
}
