using System;
using UnityEngine;

public enum AdChoice
{
    NotAsked,
    Accepted,
    Declined
}

// Players in Europe choose whether ads may use their data, before any ads start.
public static class AdConsent
{
    // The EEA with its overseas regions, the UK and Switzerland
    private const string Countries = " at be bg hr cy cz dk ee fi fr de gr hu is ie it lv li lt lu mt nl no pl pt ro sk si es se"
        + " gb ch ax gf gp mq mf re yt ";

    // Places on that list whose time zone does not start with "Europe/"
    private const string OtherTimeZones = " Atlantic/Canary Atlantic/Madeira Atlantic/Azores Atlantic/Reykjavik Atlantic/Faroe Iceland Portugal"
        + " Asia/Nicosia Asia/Famagusta Arctic/Longyearbyen Africa/Ceuta America/Cayenne America/Guadeloupe America/Martinique"
        + " America/Marigot Indian/Reunion Indian/Mayotte GB Eire Poland WET CET MET EET ";

    public static event Action Changed;

    public static AdChoice Choice
    {
        get => SaveSystem.CurrentSave.AdChoice;
        set
        {
            SaveSystem.CurrentSave.AdChoice = value;
            Changed?.Invoke();
        }
    }

    public static bool IsRequired
    {
        get
        {
#if UNITY_EDITOR
            return ConsentPopup.TestInEditor;
#elif UNITY_ANDROID
            return IsPhoneInEurope();
#else
            return false;
#endif
        }
    }

    // Asks too often rather than too rarely: a few places outside the list also use "Europe/"
    public static bool IsEuropean(string timeZone, string country)
    {
        return timeZone.StartsWith("Europe/", StringComparison.Ordinal)
            || OtherTimeZones.Contains(" " + timeZone + " ")
            || (country != "" && Countries.Contains(" " + country.ToLowerInvariant() + " "));
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    // Uses the phone's time zone and mobile network, so no location permission is needed
    private static bool IsPhoneInEurope()
    {
        try
        {
            using AndroidJavaClass timeZones = new AndroidJavaClass("java.util.TimeZone");
            using AndroidJavaObject timeZone = timeZones.CallStatic<AndroidJavaObject>("getDefault");
            using AndroidJavaClass player = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
            using AndroidJavaObject activity = player.GetStatic<AndroidJavaObject>("currentActivity");
            using AndroidJavaObject phone = activity.Call<AndroidJavaObject>("getSystemService", "phone");

            string country = phone == null ? "" : phone.Call<string>("getNetworkCountryIso") ?? "";
            return IsEuropean(timeZone.Call<string>("getID"), country);
        }
        catch (Exception e)
        {
            Debug.LogWarning("Could not tell where the player is, so consent is asked: " + e.Message);
            return true;
        }
    }
#endif
}
