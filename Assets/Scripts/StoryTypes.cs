using System;
using System.Collections.Generic;

public enum Op { Set, Add, Toggle }
public enum Cmp { Eq, Neq, Gte, Lte }

[Serializable]
public class Effect
{
    public string key;
    public Op op = Op.Add;
    public int value = 1;
}

[Serializable]
public class Condition
{
    public string key;
    public Cmp cmp = Cmp.Gte;
    public int value = 1;
}

[Serializable]
public class Choice
{
    public string label;
    public StoryNode target;
    public List<Condition> conditions = new List<Condition>();
    public List<Effect> effects = new List<Effect>();
    public bool showWhenLocked = true;
    [UnityEngine.TextArea] public string lockedHint;
}