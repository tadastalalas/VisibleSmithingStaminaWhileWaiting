using System;
using System.IO;
using System.Reflection;

namespace VisibleSmithingStaminaWhileWaiting.Compat;

// Finds types and members of optional mods that are not referenced at build time. Everything returns null when it is not there.
internal static class Reflect
{
    // One class at a time: the base classes are walked by hand, so their private and static members are found, too.
    private const BindingFlags DeclaredMembers = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance | BindingFlags.DeclaredOnly;

    internal static Type? FindType(string fullName)
    {
        foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
        {
            if (FindType(assembly, fullName) is { } type) return type;
        }
        return null;
    }

    internal static PropertyInfo? Property(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            if (current.GetProperty(name, DeclaredMembers) is { } property) return property;
        }
        return null;
    }

    internal static MethodInfo? Getter(Type type, string name)
    {
        return Property(type, name)?.GetGetMethod(true);
    }

    internal static FieldInfo? Field(Type type, string name)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            if (current.GetField(name, DeclaredMembers) is { } field) return field;
        }
        return null;
    }

    internal static MethodInfo? Method(Type type, string name, params Type[] parameters)
    {
        for (Type? current = type; current != null; current = current.BaseType)
        {
            if (current.GetMethod(name, DeclaredMembers, null, parameters, null) is { } method) return method;
        }
        return null;
    }

    private static Type? FindType(Assembly assembly, string fullName)
    {
        // Still throws when the type is there but an assembly it needs is not. Then that mod cannot work either: same as not found.
        try
        {
            return assembly.GetType(fullName, false);
        }
        catch (Exception ex) when (ex is IOException or BadImageFormatException or TypeLoadException)
        {
            return null;
        }
    }
}
