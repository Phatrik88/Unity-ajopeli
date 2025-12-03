using UnityEngine;
using TMPro;
public class Referee : MonoBehaviour
{
    public TMP_Text resultText;
    private bool winnerDeclared = false;

    private void Start()
    {
        resultText.text = "";
    }
    private void OnTriggerEnter(Collider car)
    {
        CarIdentify id = car.GetComponent<CarIdentify>();

        string winnerName = id.displayName;

        if (id.kind == Carkind.Player)
        {
            var validator = car.GetComponent<PelaajanKierrostarkastus>();
            if (validator == null)
            {
                Debug.LogError("Puuttuu Pelaajankierrostarkastus scripti");
                return;
            }

            if (!validator.AllVisitedThisLap)
            {
                Debug.Log("Pelaaja ylitti maalin, mutta checkpointit eivät ole kunnossa -> ei voittoa!");
                return;
            }
        }
        if(winnerDeclared == false)
        {
            winnerDeclared = true;
            resultText.text = $"WINNER {winnerName}";
            //Debug.Log($"WINNER: {winnerName}");
        }
        
       
    }
}
