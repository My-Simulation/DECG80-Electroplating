using System;
using UnityEngine.UI;

public interface IActivity
{
    public void StartActivity();//Start the activity from this method
    public void ResetActivity();//Reset the activity from this method
}
public interface IMenu
{
    //Introduction Button Handling
    public Button MenuButton { get; set; }
    public void OnClick_MenuButton();

    //Introduction Button Handling
    public Button IntroductionButton { get; set;}
    public void OnClick_IntroductionButton();

    //Label Button Handling
    public Button LabelButton { get; set; }
    public void OnClick_LabelButton();

    //Activity Button Handling
    public Button ActivityButton { get; set; }
    public void OnClick_ActivityButton();

    //Quiz Button Handling
    public Button QuizButton { get; set; }
    public void OnClick_QuizButton();

    //Camera focus handling
    public void CameraFocusForMenu();
    public void CameraFocusForIntroduction();
    public void CameraFocusForLabel();
    public void CameraFocusForActivity();
    public void CameraFocusForQuiz();

    //UI Related Methods
    public void ResetAllMenuButtons();
}
