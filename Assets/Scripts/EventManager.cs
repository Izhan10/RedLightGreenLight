using System;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    private static EventManager instance;

    // Dictionary to store event names and their associated actions
    private Dictionary<string, Action<object>> eventDictionary = new Dictionary<string, Action<object>>();

    public static EventManager Instance
    {
        get
        {
            if (instance == null)
            {
                // Try to find an existing manager in the scene
                instance = FindFirstObjectByType<EventManager>();

                if (instance == null)
                {
                    // Create a new one if it doesn't exist
                    GameObject obj = new GameObject("EventManager");
                    instance = obj.AddComponent<EventManager>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        // Singleton protection: ensure only one instance exists
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    // Adds a listener to a specific event
    public void Subscribe(string eventName, Action<object> listener)
    {
        if (eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            eventDictionary[eventName] = thisEvent + listener;
        }
        else
        {
            eventDictionary[eventName] = listener;
        }
    }

    // Removes a listener from a specific event
    public void Unsubscribe(string eventName, Action<object> listener)
    {
        if (eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            eventDictionary[eventName] = thisEvent - listener;
        }
    }

    // Fires the event and notifies all subscribers
    public void TriggerEvent(string eventName, object message = null)
    {
        if (eventDictionary.TryGetValue(eventName, out var thisEvent))
        {
            // The ?. operator ensures we only invoke if the action isn't null
            thisEvent?.Invoke(message);
        }
    }
}