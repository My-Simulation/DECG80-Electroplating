using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateManager : MonoBehaviour
{
    #region Singleton Region
    public static StateManager instance;
    private void Awake()
    {
        instance = this;
    }
    #endregion

    #region State Section
    [Serializable]
    public enum GameState
    {
        Main,Conduction,Convection,Radiation
    }
    public GameState ActiveState;
    public void ChangeState(GameState newState)
    {
        ActiveState = newState;
    }
    #endregion
}
