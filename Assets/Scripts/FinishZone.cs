using UnityEngine;

public class FinishZone : MonoBehaviour
{
    [SerializeField] private FinishScreen finishScreen;

    private bool finished = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !finished)
        {
            finished = true;

            float finishTime = Time.timeSinceLevelLoad;

            Debug.Log("Уровень пройден! Время: " +
                      finishTime.ToString("F2") + " секунд");

            if (finishScreen != null)
            {
                finishScreen.ShowFinish(finishTime);
            }
            else
            {
                Debug.LogError("FinishScreen не подключен!");
            }
        }
    }
}