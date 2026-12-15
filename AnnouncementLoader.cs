using UdonSharp;
using UnityEngine;
using VRC.SDKBase;
using VRC.SDK3.StringLoading;
using VRC.Udon.Common.Interfaces;
using TMPro; // Remove this if you are using legacy Unity UI Text instead of TextMeshPro

[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class AnnouncementLoader : UdonSharpBehaviour
{
    [Header("Settings")]
    [Tooltip("Paste the raw URL to your .txt file here")]
    public VRCUrl announcementUrl;

    [Header("UI Reference")]
    [Tooltip("Drag your TextMeshProUGUI component here")]
    public TextMeshProUGUI displayText;

    void Start()
    {
        LoadAnnouncement();
    }

    public void LoadAnnouncement()
    {
        if (announcementUrl == null || string.IsNullOrEmpty(announcementUrl.Get()))
        {
            Debug.LogWarning("[AnnouncementLoader] No URL provided.");
            return;
        }

        // Downloads the string and sends the result back to this UdonBehaviour
        VRCStringDownloader.LoadUrl(announcementUrl, (IUdonEventReceiver)this);
    }

    public override void OnStringLoadSuccess(IVRCStringDownload result)
    {
        if (displayText != null)
        {
            displayText.text = result.Result;
        }
    }

    public override void OnStringLoadError(IVRCStringDownload result)
    {
        Debug.LogError($"[AnnouncementLoader] Failed to load text: {result.Error}");
        if (displayText != null)
        {
            displayText.text = "Failed to load announcements.";
        }
    }
}