using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Ensures there is an EventSystem and that it has an input module
/// so UI Buttons receive clicks in all scenes.
/// </summary>
public static class EventSystemAutoFixer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void EnsureEventSystemInputModule()
    {
        var es = Object.FindFirstObjectByType<EventSystem>();
        if (es == null)
        {
            var go = new GameObject("EventSystem");
            es = go.AddComponent<EventSystem>();
            go.AddComponent<StandaloneInputModule>();
            Debug.Log("[EventSystemAutoFixer] Created EventSystem with StandaloneInputModule.");
            return;
        }

        // If using legacy input, ensure StandaloneInputModule exists
        var sim = es.GetComponent<StandaloneInputModule>();
        var inputSystemUIModule = es.GetComponent("InputSystemUIInputModule");

        if (sim == null && inputSystemUIModule == null)
        {
            es.gameObject.AddComponent<StandaloneInputModule>();
            Debug.Log("[EventSystemAutoFixer] Added StandaloneInputModule to existing EventSystem.");
        }
        else
        {
            Debug.Log("[EventSystemAutoFixer] EventSystem has an input module.");
        }
    }
}


