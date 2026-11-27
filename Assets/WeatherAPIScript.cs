using UnityEngine;
using UnityEngine.Networking;
using System.Collections;
using System.Globalization;
using TMPro;

[System.Serializable]
public class TimezoneData
{
    public int timezone;
}

public class WeatherAPIScript : MonoBehaviour
{
    public GameObject weatherTextObject;
    public GameObject timeTextObject;
    public bool use24h = false;   // Cubo 1: false (12h) | Cubo 2: true (24h)

    // COLA AQUI A TUA LINHA url (a que copiaste, com a tua chave)
    string url = "https://api.openweathermap.org/data/2.5/weather?lat=16.826583&lon=-25.085250&APPID=053254cf9eb58a53ba6391fd67e2c1d8&units=imperial";

    int tzOffset = 0;
    bool hasTimezone = false;

    void Start()
    {
        InvokeRepeating("GetDataFromWeb", 2f, 600f);
        InvokeRepeating("UpdateTime", 0f, 1f);
    }

    void GetDataFromWeb()
    {
        StartCoroutine(GetRequest(url));
    }

    void UpdateTime()
    {
        if (timeTextObject == null) return;
        string text = "--:--";
        if (hasTimezone)
        {
            System.DateTime local = System.DateTime.UtcNow.AddSeconds(tzOffset);
            string fmt = use24h ? "HH:mm" : "h:mm tt";
            text = local.ToString(fmt, CultureInfo.InvariantCulture);
        }
        timeTextObject.GetComponent<TextMeshPro>().text = text;
    }

    IEnumerator GetRequest(string uri)
    {
        using (UnityWebRequest webRequest = UnityWebRequest.Get(uri))
        {
            yield return webRequest.SendWebRequest();

            if (webRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(": Error: " + webRequest.error);
            }
            else
            {
                Debug.Log(":\nReceived: " + webRequest.downloadHandler.text);

                // fuso horario do local (segundos em relacao ao UTC)
                TimezoneData tz = JsonUtility.FromJson<TimezoneData>(webRequest.downloadHandler.text);
                tzOffset = tz.timezone;
                hasTimezone = true;
                Debug.Log("timezone offset: " + tzOffset);

                int startTemp = webRequest.downloadHandler.text.IndexOf("temp", 0);
                int endTemp = webRequest.downloadHandler.text.IndexOf(",", startTemp);
                double tempF = float.Parse(webRequest.downloadHandler.text.Substring(startTemp + 6, (endTemp - startTemp - 6)));
                int easyTempF = Mathf.RoundToInt((float)tempF);

                int startConditions = webRequest.downloadHandler.text.IndexOf("main", 0);
                int endConditions = webRequest.downloadHandler.text.IndexOf(",", startConditions);
                string conditions = webRequest.downloadHandler.text.Substring(startConditions + 7, (endConditions - startConditions - 8));

                weatherTextObject.GetComponent<TextMeshPro>().text = "" + easyTempF.ToString() + "°F\n" + conditions;
            }
        }
    }
}