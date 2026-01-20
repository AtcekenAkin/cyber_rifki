using UnityEngine;

public class SoruKutusu : MonoBehaviour
{
    [Header("Soru Ayarları")]
    [TextArea] public string soru;
    public string secenekA;
    public string secenekB;
    public bool A_SikkiDogruMu = true;

    [Header("Geri Bildirimler")]
    [TextArea] public string dogruMesaj;
    [TextArea] public string yanlisMesaj;

    private void OnTriggerEnter(Collider other) 
    {
        if (other.CompareTag("Player"))
        {
            
            FindObjectOfType<ChoiceUIController>().PaneliAc(this);
        }
    }
}



//https://www.youtube.com/shorts/tK53MBR0lH8 

//uğur hocama selamlar