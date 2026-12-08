using TMPro;
using UnityEngine;
using UnityEngine.Events;
using System;

public class StarWallet : MonoBehaviour, IRestartable
{
    private int runMoneyValue = 0;
    private int allMoneyValue = 0;
    private SaveSystem saveSystem;

    [Header("UI")] [SerializeField] private TMP_Text moneyText;

    private void Start()
    {
        runMoneyValue = 0;
        saveSystem = SaveSystem.Instance;
        allMoneyValue = saveSystem.GetMoneyValue();
        saveSystem.MoneyChanged += SetMoney;
        SetAllMoneyUI();
    }

    private void OnDisable()
    {
        saveSystem.MoneyChanged -= SetMoney;
    }

    public void AddRunMoney(int value)
    {
        runMoneyValue += value;
        SetRunMoneyUI();
    }

    public void Restart()
    {
        if (runMoneyValue > 0)
        {
            saveSystem.SaveMoney(allMoneyValue + runMoneyValue);
            runMoneyValue = 0;
            SetRunMoneyUI();
        }
    }

    public void SetAllMoneyUI()
    {
        moneyText.text = ":" + allMoneyValue.ToString();
    }

    public void SetRunMoneyUI()
    {
        moneyText.text = ":" + runMoneyValue.ToString();
    }

    void SetMoney(int value)
    {
        allMoneyValue = saveSystem.GetMoneyValue();
    }

    public int GetRunMoneyValue()
    {
        return runMoneyValue;
    }

}
