using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GaugeBar : MonoBehaviour
{
    [Header("Références UI")]
    [SerializeField] private Slider slider;
    [SerializeField] private Image pointApercu;
    [SerializeField] private TMP_Text signeApercu;

    [Header("Taille du point d'aperçu")]
    [SerializeField] private float petit = 0.5f;
    [SerializeField] private float moyen = 0.8f;
    [SerializeField] private float gros = 1.1f;

    public void Initialiser(int maximum)
    {
        slider.minValue = 0;
        slider.maxValue = maximum;
        slider.interactable = false;
        CacherApercu();
    }

    public void SetValeur(int valeur)
    {
        slider.value = valeur;
    }

    public void MontrerApercu(int variation, bool montrerSigne)
    {
        MontrerApercu(variation, montrerSigne, false);
    }

    public void MontrerApercu(int variation, bool montrerSigne, bool montrerChiffre)
    {
        if (variation == 0)
        {
            CacherApercu();
            return;
        }

        int ampleur = Mathf.Abs(variation);
        float taille = ampleur <= 5 ? petit : (ampleur <= 10 ? moyen : gros);

        if (pointApercu != null)
        {
            pointApercu.gameObject.SetActive(true);
            pointApercu.transform.localScale = new Vector3(taille, taille, 1f);
        }

        if (signeApercu != null)
        {
            signeApercu.gameObject.SetActive(montrerSigne || montrerChiffre);
            string signe = variation > 0 ? "+" : "−";
            signeApercu.text = montrerChiffre ? signe + ampleur : signe;
        }
    }

    public void CacherApercu()
    {
        if (pointApercu != null)
        {
            pointApercu.gameObject.SetActive(false);
        }

        if (signeApercu != null)
        {
            signeApercu.gameObject.SetActive(false);
        }
    }
}

