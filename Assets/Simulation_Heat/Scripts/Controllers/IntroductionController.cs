using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class IntroductionController : MonoBehaviour
{
    [SerializeField] TMP_Text IntroductionText;

    public static IntroductionController instance;
    private void Awake()
    {
        instance = this;
    }

    private void OnEnable()
    {
        SetIntroText();
    }
    public void UpdateTheText()
    {
        SetIntroText();
    }
    void SetIntroText()
    {
        if(SceneManager.GetActiveScene().name.Contains("Microorganisms"))
        {
            return;
        }
        StateManager.GameState gameState = StateManager.instance.ActiveState;
        if(gameState == StateManager.GameState.Main)
        {
            IntroductionText.text = GameManager.instance.heatMain.simulationIntroduction;
        }
        else if(gameState == StateManager.GameState.Conduction)
        {
            AudioManager.instance.Play(2);
            IntroductionText.text = GameManager.instance.heatConduction.simulationIntroduction;
        }
        else if (gameState == StateManager.GameState.Convection)
        {
            AudioManager.instance.Play(3);
            IntroductionText.text = GameManager.instance.heatConvection.simulationIntroduction;
        }
        else if (gameState == StateManager.GameState.Radiation)
        {
            AudioManager.instance.Play(20);
            IntroductionText.text = GameManager.instance.heatRadiation.simulationIntroduction;
        }
    }
}
