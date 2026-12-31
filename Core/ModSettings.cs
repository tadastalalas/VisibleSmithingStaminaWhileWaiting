using System;
using System.IO;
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
    private static ModConfiguration _xml = new();
    private static XmlSerializer? _serializer;
    private static McmBridge? _mcm;

    internal static bool ShowMessageInTheLog => _mcm != null ? _mcm.ShowMessageInTheLog() : _xml.NotificationSettings.ShowMessageInTheLog;

    internal static bool ShowMessageOnTheScreen => _mcm != null ? _mcm.ShowMessageOnTheScreen() : _xml.NotificationSettings.ShowMessageOnTheScreen;

    internal static bool ShowMessageAsPopUp => _mcm != null ? _mcm.ShowMessageAsPopUp() : _xml.NotificationSettings.ShowMessageAsPopUp;

    internal static bool StopWaitingWhenStaminaIsFull => _mcm != null ? _mcm.StopWaitingWhenStaminaIsFull() : _xml.AdditionalOptions.StopWaitingWhenStaminaIsFull;

    internal static bool UnlimitedSmithingStamina => _mcm != null ? _mcm.UnlimitedSmithingStamina() : _xml.AdditionalOptions.UnlimitedSmithingStamina;

    internal static bool VanillaStaminaRegenOnly => _mcm != null ? _mcm.VanillaStaminaRegenOnly() : _xml.AdditionalOptions.VanillaStaminaRegenOnly;

    internal static bool RegenStaminaWhileTravelling => _mcm != null ? _mcm.RegenStaminaWhileTravelling() : _xml.AdditionalOptions.RegenStaminaWhileTravelling;

    internal static int HoursToFullStaminaRegen => _mcm != null ? _mcm.HoursToFullStaminaRegen() : _xml.AdditionalOptions.HoursToFullStaminaRegen;

    internal static bool ShowNotificationsWhileTravelling => _mcm != null ? _mcm.ShowNotificationsWhileTravelling() : _xml.AdditionalOptions.ShowNotificationsWhileTravelling;

    internal static bool ShowStaminaBarsWhileWaiting => _mcm != null ? _mcm.ShowStaminaBarsWhileWaiting() : _xml.AdditionalOptions.ShowStaminaBarsWhileWaiting;

    internal static bool ShowCurrentPartysStaminaPercentWhileInTown => _mcm != null ? _mcm.ShowCurrentPartysStaminaPercentWhileInTown() : _xml.AdditionalOptions.ShowCurrentPartysStaminaPercentWhileInTown;

    internal static bool ShowCurrentStaminaPercentWhileTravelling => _mcm != null ? _mcm.ShowCurrentStaminaPercentWhileTravelling() : _xml.AdditionalOptions.ShowCurrentStaminaPercentWhileTravelling;

    internal static bool UseSmithingSkillForStaminaRegen => _mcm != null ? _mcm.UseSmithingSkillForStaminaRegen() : _xml.AdditionalOptions.UseSmithingSkillForStaminaRegen;

    internal static int StaminaImmersiveRegenDivisor => _mcm != null ? _mcm.StaminaImmersiveRegenDivisor() : _xml.AdditionalOptions.StaminaImmersiveRegenDivisor;

    internal static bool LoggingEnabled => _mcm != null ? _mcm.LoggingEnabled() : _xml.TechnicalSettings.LoggingEnabled;

    private static XmlSerializer Serializer => _serializer ??= new XmlSerializer(typeof(ModConfiguration));

    // Called on every campaign start.
    internal static void Reload()
    {
        _mcm = null;
        _xml = new ModConfiguration();

        if (McmBridge.Current is { } mcm)
        {
            if (mcm.HasSettings())
            {
                _mcm = mcm;
                return;
            }

            VsswLog.Warn("MCM is loaded but returned no settings for this mod. Using " + ModInfo.ConfigurationFileName + " instead.");
        }

        _xml = LoadFromFile();
    }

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
