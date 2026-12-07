using System;
using System.Collections.Generic;

public class WorldState
{
    readonly Dictionary<string, int> values = new Dictionary<string, int>();
    public event Action<string, int> Changed;

    public int Get(string key)
    {
        return values.TryGetValue(key, out var v) ? v : 0;
    }

    public void Set(string key, int value)
    {
        values[key] = value;
        Changed?.Invoke(key, value);
    }

    public void Apply(Effect e)
    {
        int cur = Get(e.key);
        int next;
        switch (e.op)
        {
            case Op.Set: next = e.value; break;
            case Op.Add: next = cur + e.value; break;
            default: next = cur == 0 ? 1 : 0; break;
        }
        Set(e.key, next);
    }

    public bool Check(Condition c)
    {
        int x = Get(c.key);
        switch (c.cmp)
        {
            case Cmp.Eq: return x == c.value;
            case Cmp.Neq: return x != c.value;
            case Cmp.Gte: return x >= c.value;
            default: return x <= c.value;
        }
    }

    public bool CheckAll(List<Condition> conditions)
    {
        if (conditions == null) return true;
        foreach (var c in conditions)
            if (!Check(c)) return false;
        return true;
    }

    public void Clear()
    {
        values.Clear();
    }
}