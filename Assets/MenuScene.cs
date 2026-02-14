using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MenuScene : MonoBehaviour
{
    public Slider progressBar;
    public GameObject logo;
    public GameObject touchPanel;
    public Button continueButton;
    
    private float fillTime = 4f; 
    private float sceneLoadDelay = 0.5f; 
    void Start()
    {
        progressBar.gameObject.SetActive(true);
        logo.SetActive(true);
        touchPanel.SetActive(false);
        StartCoroutine(FillSlider());
        continueButton.onClick.AddListener(() => StartCoroutine(LoadNextScene()));
    }

   IEnumerator FillSlider()
    {
        float elapsedTime = 0f;

        while (elapsedTime < fillTime)
        {
            progressBar.value = elapsedTime / fillTime;
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        progressBar.value = 1f;

        progressBar.gameObject.SetActive(false);
        logo.SetActive(false);
        touchPanel.SetActive(true);
        continueButton.gameObject.SetActive(true);
    }

    IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(sceneLoadDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
