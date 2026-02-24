using UnityEngine;
using System.Collections;
using System.IO;
using System;
using System.Text;
#if UNITY_2019_1_OR_NEWER
using UnityEngine.Networking;
#endif

/// <summary>
/// Minimal dialogue stub. Press T (handled by NPCController) to start a "conversation".
/// Replace RequestLLM() with your own HTTP call to an LLM or local server.
/// </summary>
public class DialogueManager : MonoBehaviour
{
    [TextArea] public string systemPrompt =
        "You are a friendly NPC. Keep replies short (1-2 sentences).";

    public string playerGreeting = "Hello!";
    public Action<string> OnNewReply;

    [ContextMenu("Test One Line")]
    public void StartConversation()
    {
        StartCoroutine(RequestLLM(playerGreeting, reply =>
        {
            Debug.Log("[NPC] " + reply);
            OnNewReply?.Invoke(reply);
            // TODO: send 'reply' to TTS system and optionally to SimpleLipSync
        }));
    }

    IEnumerator RequestLLM(string message, Action<string> onDone)
    {
        // TODO: Replace with your endpoint.
        // For safety, here we just echo a placeholder reply after a short delay.
        yield return new WaitForSeconds(0.5f);
        string fake = "Nice to meet you. How can I help?";
        onDone?.Invoke(fake);
    }
}
