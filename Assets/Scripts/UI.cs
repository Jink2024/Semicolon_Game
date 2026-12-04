using System.Collections;
using UnityEngine;
using TMPro;

public class UI : MonoBehaviour
{
    public GameObject GuidanceCounselorText;
    //public PlayerName PlayerName;
    public TMP_Text playerOverHead;
    public MistakeTracker MistakeTracker;
    
    [SerializeField] private GameObject pauseMenuPanel;
    

    public void SendText()
    {
        GuidanceCounselorText.SetActive(true);
        Invoke("UnSendText", 2f);
        MistakeTracker.IncrementMistakes(1);
    }

    public void UnSendText()
    {
        GuidanceCounselorText.SetActive(false);
    }
    
    void Start()
    {
        //PlayerName.InputYourName();
        playerOverHead.text = PlayerName.playername;
    }
    
}