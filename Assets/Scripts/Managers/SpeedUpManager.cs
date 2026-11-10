using UnityEngine;
using UnityEngine.UI;

public class SpeedUpManager : MonoBehaviour
{
    public bool spedUp = false;
    public float speed = 2f;
    public void SpeedToggle()
    {
        spedUp = !spedUp;
        Time.timeScale = spedUp ? speed : 1f;
    }
}
