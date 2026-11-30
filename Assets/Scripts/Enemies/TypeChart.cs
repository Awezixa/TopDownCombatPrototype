using System;
using UnityEngine;
using static ElementType;

public enum ElementType
{
    None, Normal, Fighting, Psychic, Dark
}

[CreateAssetMenu(menuName = "Combat/Type Chart")]
public class TypeChart : ScriptableObject
{
    [SerializeField] private float[] multipliers;   // row = attacker, column = defender

    private static TypeChart instance;
    private static TypeChart Instance
    {
        get
        {
            if (instance == null) instance = Resources.Load<TypeChart>("TypeChart");//loading typechart if doesnt exist
            return instance;
        }
    }

    private static int Count => Enum.GetValues(typeof(ElementType)).Length;

    public static float Get(ElementType attacker, ElementType defender)
    {
        if (attacker == None || defender == None) return 1f;   // untyped is neutral
        TypeChart chart = Instance;
        if (chart == null) return 1f;

        if (chart.multipliers == null || chart.multipliers.Length != Count * Count) chart.FillDefaults();
        return chart.multipliers[(int)attacker * Count + (int)defender];
    }

    private void Set(ElementType atk, float mult, params ElementType[] defenders)//sets enemy and player types as well as damage resistances and weaknessess
    {
        foreach (ElementType d in defenders) multipliers[(int)atk * Count + (int)d] = mult;
    }

    [ContextMenu("Fill with defaults")]
    private void FillDefaults()
    {
        multipliers = new float[Count * Count];
        for (int i = 0; i < multipliers.Length; i++) multipliers[i] = 1f;

        // Dark (the player)
        Set(Dark, 2f, Psychic);              // weak
        Set(Dark, 0.5f, Fighting, Dark);     // resistant
    }
}