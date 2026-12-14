using System;
using System.Collections.Generic;
using UnityEngine;
#if UNITY_6000_5_OR_NEWER
using Unity.Scripting.LifecycleManagement;
#endif

#if UNITY_6000_5_OR_NEWER
[NoAutoStaticsCleanup]
#endif
public class AttribioThreadDispatcher : MonoBehaviour
{
    private static readonly Queue<Action> executionQueue = new Queue<Action>();
    private static AttribioThreadDispatcher instance;

    public static void RunOnMainThread(Action action)
    {
        if (action == null)
        {
            return;
        }

        lock (executionQueue)
        {
            executionQueue.Enqueue(action);
        }
    }

    private void Update()
    {
        while (executionQueue.Count > 0)
        {
            Action action;
            lock (executionQueue)
            {
                action = executionQueue.Dequeue();
            }
            if (action != null)
            {
                action.Invoke();
            }
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (instance == null)
        {
            GameObject obj = new GameObject("AttribioThreadDispatcher");
            instance = obj.AddComponent<AttribioThreadDispatcher>();
            DontDestroyOnLoad(obj);
        }
    }
}
