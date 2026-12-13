using UnityEngine;

/// <summary>Fail loudly: names the object and the empty field.</summary>
public static class RefCheck
{
    public static bool Require(UnityEngine.Object value, UnityEngine.Object owner, string field)
    {
        if (value != null) return true;
        Debug.LogError($"[{owner.name}] Inspector field \"{field}\" is empty on {owner.GetType().Name}.", owner);
        return false;
    }

    public static bool RequireText(string value, UnityEngine.Object owner, string field)
    {
        if (!string.IsNullOrEmpty(value)) return true;
        Debug.LogError($"[{owner.name}] Text field \"{field}\" is empty on {owner.GetType().Name}.", owner);
        return false;
    }
}
