using System;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Serialization;
using VisibleSmithingStaminaWhileWaiting.Data;
using VisibleSmithingStaminaWhileWaiting.Diagnostics;

namespace VisibleSmithingStaminaWhileWaiting.Core;

// The only place mod code reads settings from. MCM loaded -> MCM. MCM not loaded -> ModConfiguration.xml.
internal static class ModSettings
{
    private const string McmAssemblyName = "MCMv5";

    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static bool _useMcm;

    internal static bool ShowMessageInTheLog => _useMcm ? McmShowMessageInTheLog() : _xml.NotificationSettings.ShowMessageInTheLog;

    internal static bool ShowMessageOnTheScreen => _useMcm ? McmShowMessageOnTheScreen() : _xml.NotificationSettings.ShowMessageOnTheScreen;

    internal static bool ShowMessageAsPopUp => _useMcm ? McmShowMessageAsPopUp() : _xml.NotificationSettings.ShowMessageAsPopUp;

    internal static bool StopWaitingWhenStaminaIsFull => _useMcm ? McmStopWaitingWhenStaminaIsFull() : _xml.AdditionalOptions.StopWaitingWhenStaminaIsFull;

    internal static bool RegenStaminaWhileTravelling => _useMcm ? McmRegenStaminaWhileTravelling() : _xml.AdditionalOptions.RegenStaminaWhileTravelling;

    internal static int HoursToFullStaminaRegen => _useMcm ? McmHoursToFullStaminaRegen() : _xml.AdditionalOptions.HoursToFullStaminaRegen;

    internal static bool ShowNotificationsWhileTravelling => _useMcm ? McmShowNotificationsWhileTravelling() : _xml.AdditionalOptions.ShowNotificationsWhileTravelling;

    internal static bool ShowCurrentPartysStaminaPercentWhileInTown => _useMcm ? McmShowCurrentPartysStaminaPercentWhileInTown() : _xml.AdditionalOptions.ShowCurrentPartysStaminaPercentWhileInTown;

    internal static bool ShowCurrentStaminaPercentWhileTravelling => _useMcm ? McmShowCurrentStaminaPercentWhileTravelling() : _xml.AdditionalOptions.ShowCurrentStaminaPercentWhileTravelling;

    internal static bool UseSmithingSkillForStaminaRegen => _useMcm ? McmUseSmithingSkillForStaminaRegen() : _xml.AdditionalOptions.UseSmithingSkillForStaminaRegen;

    internal static int StaminaImmersiveRegenDivisor => _useMcm ? McmStaminaImmersiveRegenDivisor() : _xml.AdditionalOptions.StaminaImmersiveRegenDivisor;

    internal static bool LoggingEnabled => _useMcm ? McmLoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every campaign start.
    internal static void Reload()
    {
        _useMcm = false;
        _xml = new ModConfiguration();

        if (IsMcmLoaded())
        {
            if (McmHasSettings())
            {
                _useMcm = true;
                return;
            }

            VsswLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

    private static bool IsMcmLoaded()
    {
        Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
        for (int i = 0; i < assemblies.Length; i++)
        {
            if (assemblies[i].GetName().Name == McmAssemblyName) return true;
        }

        return false;
    }

    // Every method that touches MCMSettings must be NoInlining and may only be called when MCM is loaded.
    // Otherwise the game tries to load MCM's classes and crashes when MCM is not installed.
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmHasSettings() => MCMSettings.Instance != null;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowMessageInTheLog() => MCMSettings.Instance?.ShowMessageInTheLog ?? ModConfiguration.ShowMessageInTheLogDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowMessageOnTheScreen() => MCMSettings.Instance?.ShowMessageOnTheScreen ?? ModConfiguration.ShowMessageOnTheScreenDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowMessageAsPopUp() => MCMSettings.Instance?.ShowMessageAsPopUp ?? ModConfiguration.ShowMessageAsPopUpDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmStopWaitingWhenStaminaIsFull() => MCMSettings.Instance?.StopWaitingWhenStaminaIsFull ?? ModConfiguration.StopWaitingWhenStaminaIsFullDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmRegenStaminaWhileTravelling() => MCMSettings.Instance?.RegenStaminaWhileTravelling ?? ModConfiguration.RegenStaminaWhileTravellingDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmHoursToFullStaminaRegen() => MCMSettings.Instance?.HoursToFullStaminaRegen ?? ModConfiguration.HoursToFullStaminaRegenDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowNotificationsWhileTravelling() => MCMSettings.Instance?.ShowNotificationsWhileTravelling ?? ModConfiguration.ShowNotificationsWhileTravellingDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowCurrentPartysStaminaPercentWhileInTown() => MCMSettings.Instance?.ShowCurrentPartysStaminaPercentWhileInTown ?? ModConfiguration.ShowCurrentPartysStaminaPercentWhileInTownDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmShowCurrentStaminaPercentWhileTravelling() => MCMSettings.Instance?.ShowCurrentStaminaPercentWhileTravelling ?? ModConfiguration.ShowCurrentStaminaPercentWhileTravellingDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmUseSmithingSkillForStaminaRegen() => MCMSettings.Instance?.UseSmithingSkillForStaminaRegen ?? ModConfiguration.UseSmithingSkillForStaminaRegenDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static int McmStaminaImmersiveRegenDivisor() => MCMSettings.Instance?.StaminaImmersiveRegenDivisor ?? ModConfiguration.StaminaImmersiveRegenDivisorDefault;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static bool McmLoggingEnabled() => MCMSettings.Instance?.LoggingEnabled ?? ModConfiguration.LoggingEnabledDefault;

    private static ModConfiguration LoadFromFile()
    {
        string path = Path.Combine(ModInfo.ModuleRoot, ModInfo.ConfigurationFileName);
        ModConfiguration configuration = new();

        if (!File.Exists(path))
        {
            VsswLog.Warn(ModInfo.ConfigurationFileName + " was missing. Created it with the default settings.");
            TryWrite(path, configuration);
            return configuration;
        }

        try
        {
            configuration = Read(path);
            if (!HasEverySetting(path, configuration))
            {
                VsswLog.Warn(ModInfo.ConfigurationFileName + " had missing settings. Added them with their default values.");
                TryWrite(path, configuration);
            }
        }
        catch (Exception ex) when (ex is InvalidOperationException or XmlException)
        {
            VsswLog.Warn(ModInfo.ConfigurationFileName + " was broken and was replaced with the default settings. Reason: " + (ex.InnerException?.Message ?? ex.Message));
            configuration = new ModConfiguration();
            TryWrite(path, configuration);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            VsswLog.Warn(ModInfo.ConfigurationFileName + " could not be opened. Using the default settings. Reason: " + ex.Message);
            configuration = new ModConfiguration();
        }

        // Out-of-range values are corrected in memory only; the file keeps what the player typed.
        configuration.Clamp();
        return configuration;
    }

    private static ModConfiguration Read(string path)
    {
        using FileStream stream = File.OpenRead(path);
        return Serializer.Deserialize(stream) as ModConfiguration ?? new ModConfiguration();
    }

    private static void TryWrite(string path, ModConfiguration configuration)
    {
        try
        {
            XmlWriterSettings writerSettings = new() { Indent = true, Encoding = Encoding.UTF8 };
            using XmlWriter writer = XmlWriter.Create(path, writerSettings);
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            VsswLog.Warn(ModInfo.ConfigurationFileName + " could not be written. The settings are kept in memory for this session. Reason: " + ex.Message);
        }
    }

    private static bool HasEverySetting(string path, ModConfiguration configuration)
    {
        XDocument complete = new();
        using (XmlWriter writer = complete.CreateWriter())
        {
            Serializer.Serialize(writer, configuration, NoNamespaces());
        }

        XElement? fileRoot = XDocument.Load(path).Root;
        return fileRoot != null && complete.Root != null && ContainsEveryElement(fileRoot, complete.Root);
    }

    private static bool ContainsEveryElement(XElement actual, XElement expected)
    {
        foreach (XElement expectedChild in expected.Elements())
        {
            XElement? actualChild = actual.Element(expectedChild.Name);
            if (actualChild == null || !ContainsEveryElement(actualChild, expectedChild)) return false;
        }

        return true;
    }

    private static XmlSerializerNamespaces NoNamespaces()
    {
        XmlSerializerNamespaces namespaces = new();
        namespaces.Add(string.Empty, string.Empty);
        return namespaces;
    }
}
