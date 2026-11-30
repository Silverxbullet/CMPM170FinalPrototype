using UnityEditor;
using UnityEngine;

public static class BurgerPrototypeChecks
{
    [MenuItem("Tools/Burger Prototype/Check Recipe and Delivery Rules")]
    public static void Run()
    {
        Debug.Log(BurgerRulesChecks.RunAll());
    }
}
