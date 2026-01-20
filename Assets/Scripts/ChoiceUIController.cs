using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class ChoiceUIController : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI soruText;
    public TextMeshProUGUI butonAText;
    public TextMeshProUGUI butonBText;
    public TextMeshProUGUI geriBildirimText;

    private SoruKutusu aktifKutu;

    void Start() 
    { 
        if(panel != null) panel.SetActive(false); 
    }

    public void PaneliAc(SoruKutusu kutu)
    {
        aktifKutu = kutu;
        soruText.text = kutu.soru;
        butonAText.text = kutu.secenekA;
        butonBText.text = kutu.secenekB;
        geriBildirimText.text = ""; 
        
        panel.SetActive(true);
        Time.timeScale = 0f; 
    }

    public void CevapVer(bool secimA)
    {
        if (secimA == aktifKutu.A_SikkiDogruMu)
        {
            geriBildirimText.color = Color.green;
            geriBildirimText.text = aktifKutu.dogruMesaj;
            StartCoroutine(BekleVeKapat()); 
        }
        else
        {
            geriBildirimText.color = Color.red;
            geriBildirimText.text = aktifKutu.yanlisMesaj;
        }
    }

    IEnumerator BekleVeKapat()
    {
        yield return new WaitForSecondsRealtime(1.5f);
        Kapat();
    }

    public void Kapat()
    {
        panel.SetActive(false);
        Time.timeScale = 1f; 
    }
}