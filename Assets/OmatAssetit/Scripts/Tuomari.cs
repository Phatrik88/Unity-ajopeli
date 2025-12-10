using UnityEngine;
using TMPro;
public class Referee : MonoBehaviour
{
    public TMP_Text resultText;
    public int kierrostenMaara = 3;
    private bool winnerDeclared = false;

    private void Start()
    {
        resultText.text = "";
    }
    private void OnTriggerEnter(Collider car)
    {
        CarIdentify id = car.GetComponent<CarIdentify>();

        if(id == null)
        {
            return;
        }

        LapCounter lap = car.GetComponent<LapCounter>();


       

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
            int tmpLap =lap.lapsCompleted;
            validator.UpdateLapsText(tmpLap +1,kierrostenMaara);
            validator.ResetLap();
        }

        lap.lapsCompleted++;

        if(winnerDeclared == false && lap.lapsCompleted >= kierrostenMaara)
        {
            string winnerName = id.displayName;
            winnerDeclared = true;
            resultText.text = $"WINNER {winnerName}";
            GameManager.Instance.Phase = RacePhase.Finished;
            //Debug.Log($"WINNER: {winnerName}");
        }
        
       
    }
}
