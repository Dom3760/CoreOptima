using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Win32;

namespace CoreOptima
{
    public class WindowsRestoreManifest
    {
        [JsonPropertyName("manifestVersion")]
        public string ManifestVersion { get; set; } = "1.2.0";
        [JsonPropertyName("capturedAt")]
        public string CapturedAt { get; set; }
        [JsonPropertyName("capturedByUser")]
        public string CapturedByUser { get; set; }
        [JsonPropertyName("machineName")]
        public string MachineName { get; set; }
        [JsonPropertyName("osVersion")]
        public OsVersion OsVersion { get; set; }
        [JsonPropertyName("entries")]
        public List<ManifestEntry> Entries { get; set; }
        [JsonPropertyName("integrityHash")]
        public string IntegrityHash { get; set; }
    }

    public class OsVersion
    {
        [JsonPropertyName("caption")]
        public string Caption { get; set; }
        [JsonPropertyName("buildNumber")]
        public string BuildNumber { get; set; }
        [JsonPropertyName("updateBuild")]
        public string UpdateBuild { get; set; }
        [JsonPropertyName("edition")]
        public string Edition { get; set; }
        [JsonPropertyName("architecture")]
        public string Architecture { get; set; }
    }

    public class ManifestEntry
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        [JsonPropertyName("logicalName")]
        public string LogicalName { get; set; }
        [JsonPropertyName("category")]
        public string Category { get; set; }
        [JsonPropertyName("deliveryMechanism")]
        public string DeliveryMechanism { get; set; }
        [JsonPropertyName("wrpProtected")]
        public bool WrpProtected { get; set; }
        [JsonPropertyName("lgpoPolicyRef")]
        public string LgpoPolicyRef { get; set; }
        [JsonPropertyName("dismFeatureRef")]
        public string DismFeatureRef { get; set; }
        [JsonPropertyName("atomicGroupId")]
        public string AtomicGroupId { get; set; }
        [JsonPropertyName("captureStatus")]
        public string CaptureStatus { get; set; }
        [JsonPropertyName("beforeState")]
        public RegistryState BeforeState { get; set; }
        [JsonPropertyName("valueConstraints")]
        public ValueConstraints ValueConstraints { get; set; }
        [JsonPropertyName("notes")]
        public string Notes { get; set; }
    }

    public class RegistryState
    {
        [JsonPropertyName("hive")]
        public string Hive { get; set; }

        [JsonPropertyName("keyPath")]
        public string KeyPath { get; set; }

        [JsonPropertyName("valueName")]
        public string ValueName { get; set; }

        [JsonPropertyName("valueType")]
        public string ValueType { get; set; }

        // This is the ONLY line we are changing (object -> JsonElement?)
        [JsonPropertyName("valueData")]
        public JsonElement? ValueData { get; set; }

        [JsonPropertyName("binaryValueData")]
        public string BinaryValueData { get; set; }

        [JsonPropertyName("binaryByteLength")]
        public int? BinaryByteLength { get; set; }

        [JsonPropertyName("optionalFeatureState")]
        public OptionalFeatureState OptionalFeatureState { get; set; }

        [JsonPropertyName("enumeratedValues")]
        public List<EnumeratedValue> EnumeratedValues { get; set; }

        [JsonPropertyName("keyAcl")]
        public string KeyAcl { get; set; }
    }

    public class EnumeratedValue
    {
        [JsonPropertyName("valueName")]
        public string ValueName { get; set; }
        [JsonPropertyName("valueType")]
        public string ValueType { get; set; }
        [JsonPropertyName("valueData")]
        public string ValueData { get; set; }
    }

    public class OptionalFeatureState
    {
        [JsonPropertyName("featureName")]
        public string FeatureName { get; set; }
        [JsonPropertyName("state")]
        public string State { get; set; }
        [JsonPropertyName("restartRequired")]
        public bool RestartRequired { get; set; }
        [JsonPropertyName("dismQueryCommand")]
        public string DismQueryCommand { get; set; }
        [JsonPropertyName("skuAvailability")]
        public string SkuAvailability { get; set; }
    }

    public class ValueConstraints
    {
        [JsonPropertyName("disableValue")]
        public object DisableValue { get; set; }
        [JsonPropertyName("restoreValue")]
        public object RestoreValue { get; set; }
        [JsonPropertyName("featureRestoreState")]
        public string FeatureRestoreState { get; set; }
        [JsonPropertyName("knownValues")]
        public List<KnownValue> KnownValues { get; set; }
        [JsonPropertyName("editionRestriction")]
        public string EditionRestriction { get; set; }
        [JsonPropertyName("requiresReboot")]
        public bool RequiresReboot { get; set; }
        [JsonPropertyName("requiresGPRefresh")]
        public bool RequiresGPRefresh { get; set; }
        [JsonPropertyName("requiresServiceRestart")]
        public string RequiresServiceRestart { get; set; }
    }

    public class KnownValue
    {
        [JsonPropertyName("value")]
        public object Value { get; set; }
        [JsonPropertyName("meaning")]
        public string Meaning { get; set; }
    }

    public class OSMaintenanceModule
    {
        public void Optimize(string manifestOutputPath)
        {
            var manifest = new WindowsRestoreManifest
            {
                ManifestVersion = "1.2.0",
                CapturedAt = DateTime.UtcNow.ToString("o"),
                CapturedByUser = System.Security.Principal.WindowsIdentity.GetCurrent().Name,
                MachineName = Environment.MachineName,
                OsVersion = GetOsVersion(),
                Entries = new List<ManifestEntry>()
            };

            // Capture TT-001 through TT-004
            manifest.Entries.Add(CaptureEntry("TT-001", "Tips — Start Menu App Suggestions", "Tips", "DirectRegistry", false, null, null, "ATOMIC-TT", "HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338389Enabled"));
            manifest.Entries.Add(CaptureEntry("TT-002", "Tips — Lock Screen Spotlight Tips", "Tips", "DirectRegistry", false, null, null, "ATOMIC-TT", "HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled"));
            manifest.Entries.Add(CaptureEntry("TT-003", "Tips — System Pane / Settings Suggestions", "Tips", "DirectRegistry", false, null, null, "ATOMIC-TT", "HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled"));
            manifest.Entries.Add(CaptureEntry("TT-004", "Tips — Soft Landing Feature Suggestions", "Tips", "DirectRegistry", false, null, null, "ATOMIC-TT", "HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SoftLandingEnabled"));

            // Capture SI-001
            manifest.Entries.Add(CaptureEntry("SI-001", "Search Indexing — WSearch Service Start Type", "SearchIndexing", "LgpoGroupPolicy", true, "POL-SI-001", null, null, "HKLM", @"SYSTEM\CurrentControlSet\Services\WSearch", "Start", "WSearch"));

            // Capture WS-001 and WS-002
            manifest.Entries.Add(CaptureEntry("WS-001", "Windows Sandbox — Machine-Level Policy Gate", "WindowsSandbox", "LgpoGroupPolicy", true, "POL-WS-001", null, "ATOMIC-WS", "HKLM", @"SOFTWARE\Policies\Microsoft\Windows\Sandbox", "AllowSandbox"));
            manifest.Entries.Add(CaptureDismFeature("WS-002", "Windows Sandbox — Optional Feature State", "WindowsSandbox", "DismOptionalFeature", true, "DISM-WS-002", "ATOMIC-WS", "Containers-DisposableClientVM"));

            // Capture HV-001, HV-002, HV-003
            // ATOMIC-HV requires HV-003 to execute first during restore. Since restore iterates in reverse index order,
            // we capture HV-003 last among the group.
            manifest.Entries.Add(CaptureEntry("HV-001", "Hyper-V — VMMS Service Start Type", "HyperV", "LgpoGroupPolicy", true, "POL-HV-001", null, "ATOMIC-HV", "HKLM", @"SYSTEM\CurrentControlSet\Services\vmms", "Start", "vmms"));
            manifest.Entries.Add(CaptureEntry("HV-002", "Hyper-V — HvHost Service Start Type", "HyperV", "LgpoGroupPolicy", true, "POL-HV-001", null, "ATOMIC-HV", "HKLM", @"SYSTEM\CurrentControlSet\Services\HvHost", "Start", "HvHost"));
            manifest.Entries.Add(CaptureDismFeature("HV-003", "Hyper-V — Optional Feature State", "HyperV", "DismOptionalFeature", true, "DISM-HV-003", "ATOMIC-HV", "Microsoft-Hyper-V-All"));

            // Capture SM-001
            manifest.Entries.Add(CaptureEntry("SM-001", "SysMain — Service Start Type", "SysMain", "LgpoGroupPolicy", true, "POL-SM-001", null, null, "HKLM", @"SYSTEM\CurrentControlSet\Services\SysMain", "Start", "SysMain"));

            manifest.IntegrityHash = ComputeEntriesHash(manifest.Entries);

            var options = new JsonSerializerOptions { WriteIndented = true, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            File.WriteAllText(manifestOutputPath, JsonSerializer.Serialize(manifest, options));

            ApplyTweaks();
        }

        public void Rollback(string manifestPath)
        {
            var json = File.ReadAllText(manifestPath);
            var manifest = JsonSerializer.Deserialize<WindowsRestoreManifest>(json);

            if (manifest.IntegrityHash != ComputeEntriesHash(manifest.Entries))
            {
                throw new InvalidOperationException("Integrity hash mismatch! Manifest has been tampered with.");
            }

            StringBuilder lgpoContent = new StringBuilder();
            List<string> servicesToStop = new List<string>();

            // Strict reverse order application
            for (int i = manifest.Entries.Count - 1; i >= 0; i--)
            {
                var entry = manifest.Entries[i];

                if (entry.CaptureStatus == "FeatureQueryFailed")
                {
                    throw new InvalidOperationException($"Abort: Feature query failed for {entry.Id}. Cannot safely restore atomic group {entry.AtomicGroupId}.");
                }

                if (entry.DeliveryMechanism == "DismOptionalFeature")
                {
                    string targetState = entry.ValueConstraints?.FeatureRestoreState;
                    if (targetState != null)
                    {
                        var currentState = GetDismFeatureState(entry.BeforeState.OptionalFeatureState.FeatureName);
                        if (currentState.state != targetState)
                        {
                            if (targetState == "Enabled")
                            {
                                RunProcess("dism.exe", $"/Online /Enable-Feature /FeatureName:{entry.BeforeState.OptionalFeatureState.FeatureName} /All /NoRestart");
                            }
                            else if (targetState == "Disabled")
                            {
                                RunProcess("dism.exe", $"/Online /Disable-Feature /FeatureName:{entry.BeforeState.OptionalFeatureState.FeatureName} /NoRestart");
                            }
                        }
                    }
                }
                else if (entry.DeliveryMechanism == "LgpoGroupPolicy" && entry.WrpProtected)
                {
                    if (entry.CaptureStatus == "KeyNotFound" || entry.BeforeState.ValueType == "KEY_ABSENT")
                    {
                        string directive = entry.BeforeState.Hive == "HKLM" ? "Computer" : "User";
                        AppendLgpoBlock(lgpoContent, directive, entry.BeforeState.KeyPath, entry.BeforeState.ValueName, "DELETE");
                    }
                    else
                    {
                        string directive = entry.BeforeState.Hive == "HKLM" ? "Computer" : "User";
                        string valueData = GetLgpoValueString(entry.BeforeState);
                        AppendLgpoBlock(lgpoContent, directive, entry.BeforeState.KeyPath, entry.BeforeState.ValueName, valueData);
                    }
                }
                else if (entry.DeliveryMechanism == "DirectRegistry")
                {
                    RestoreDirectRegistry(entry.BeforeState);
                }

                if (!string.IsNullOrEmpty(entry.ValueConstraints?.RequiresServiceRestart))
                {
                    servicesToStop.Add(entry.ValueConstraints.RequiresServiceRestart);
                }
            }

            // Execute aggregated LGPO blocks
            if (lgpoContent.Length > 0)
            {
                RunLgpo(lgpoContent.ToString());
                RunProcess("gpupdate.exe", "/force");
            }

            // Process service stops mapped to the rollback values
            foreach (var svc in servicesToStop.Distinct())
            {
                RunProcess("sc.exe", $"stop {svc}");
            }
        }

        private OsVersion GetOsVersion()
        {
            string caption = "Microsoft Windows 11 Pro";
            string build = "";
            string ubr = "";
            string edition = "Pro";

            try
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion"))
                {
                    if (key != null)
                    {
                        caption = key.GetValue("ProductName")?.ToString() ?? caption;
                        build = key.GetValue("CurrentBuild")?.ToString() ?? "";
                        ubr = key.GetValue("UBR")?.ToString() ?? "";
                        edition = key.GetValue("EditionID")?.ToString() ?? edition;

                        if (edition.Contains("Enterprise", StringComparison.OrdinalIgnoreCase)) edition = "Enterprise";
                        else if (edition.Contains("Education", StringComparison.OrdinalIgnoreCase)) edition = "Education";
                        else if (edition.Contains("Home", StringComparison.OrdinalIgnoreCase)) edition = "Home";
                        else if (edition.Contains("Pro", StringComparison.OrdinalIgnoreCase)) edition = "Pro";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to retrieve OS Version details: {ex.Message}");
            }

            return new OsVersion
            {
                Caption = caption,
                BuildNumber = build,
                UpdateBuild = ubr,
                Edition = edition,
                Architecture = System.Runtime.InteropServices.RuntimeInformation.OSArchitecture.ToString()
            };
        }

        private ManifestEntry CaptureEntry(string id, string name, string category, string mechanism, bool wrp, string lgpoRef, string dismRef, string atomicId, string hive, string key, string valName, string serviceRestart = null)
        {
            var state = CaptureRegistryState(hive, key, valName);
            return new ManifestEntry
            {
                Id = id,
                LogicalName = name,
                Category = category,
                DeliveryMechanism = mechanism,
                WrpProtected = wrp,
                LgpoPolicyRef = lgpoRef,
                DismFeatureRef = dismRef,
                AtomicGroupId = atomicId,
                CaptureStatus = state.ValueType == "KEY_ABSENT" ? "ValueNotFound" : "Captured",
                BeforeState = state,
                ValueConstraints = new ValueConstraints
                {
                    RequiresServiceRestart = serviceRestart
                }
            };
        }

        private ManifestEntry CaptureDismFeature(string id, string name, string category, string mechanism, bool wrp, string dismRef, string atomicId, string featureName)
        {
            var (stateStr, restartReq, success) = GetDismFeatureState(featureName);

            var state = new RegistryState
            {
                ValueType = "FEATURE_STATE",
                OptionalFeatureState = new OptionalFeatureState
                {
                    FeatureName = featureName,
                    State = stateStr,
                    RestartRequired = restartReq,
                    DismQueryCommand = $"DISM /Online /Get-FeatureInfo /FeatureName:{featureName}"
                }
            };

            return new ManifestEntry
            {
                Id = id,
                LogicalName = name,
                Category = category,
                DeliveryMechanism = mechanism,
                WrpProtected = wrp,
                DismFeatureRef = dismRef,
                AtomicGroupId = atomicId,
                CaptureStatus = success ? "Captured" : "FeatureQueryFailed",
                BeforeState = state,
                ValueConstraints = new ValueConstraints
                {
                    FeatureRestoreState = success ? stateStr : null
                }
            };
        }

        private RegistryState CaptureRegistryState(string hiveName, string keyPath, string valueName)
        {
            var state = new RegistryState
            {
                Hive = hiveName,
                KeyPath = keyPath,
                ValueName = valueName,
                ValueType = "KEY_ABSENT"
            };

            try
            {
                RegistryKey baseKey = GetHive(hiveName);
                using (RegistryKey key = baseKey.OpenSubKey(keyPath))
                {
                    if (key != null)
                    {
                        object val = key.GetValue(valueName);
                        if (val != null)
                        {
                            RegistryValueKind kind = key.GetValueKind(valueName);
                            state.ValueType = GetRegistryTypeString(kind);
                            state.ValueData = val;
                        }
                    }
                }
            }
            catch (SecurityException ex)
            {
                Debug.WriteLine($"SecurityException accessing {hiveName}\\{keyPath}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception accessing {hiveName}\\{keyPath}: {ex.Message}");
            }

            return state;
        }

        private (string state, bool restartReq, bool success) GetDismFeatureState(string featureName)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "dism.exe",
                    Arguments = $"/Online /Get-FeatureInfo /FeatureName:{featureName}",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (var process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                    if (process.ExitCode != 0)
                        return ("Absent", false, false);

                    string output = process.StandardOutput.ReadToEnd();
                    string state = "Disabled";
                    bool restartReq = false;

                    foreach (string line in output.Split('\n'))
                    {
                        if (line.Contains("State :"))
                        {
                            if (line.Contains("Enable Pending")) state = "EnablePending";
                            else if (line.Contains("Disable Pending")) state = "DisablePending";
                            else if (line.Contains("Enabled")) state = "Enabled";
                            else state = "Disabled";
                        }
                        if (line.Contains("Restart Required :") && line.Contains("Yes"))
                        {
                            restartReq = true;
                        }
                    }

                    return (state, restartReq, true);
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"DISM Query failed: {ex.Message}");
                return ("Absent", false, false);
            }
        }

        private void RestoreDirectRegistry(RegistryState state)
        {
            try
            {
                RegistryKey baseKey = GetHive(state.Hive);
                using (RegistryKey key = baseKey.OpenSubKey(state.KeyPath, true))
                {
                    if (key == null)
                    {
                        if (state.ValueType != "KEY_ABSENT")
                        {
                            using (RegistryKey newKey = baseKey.CreateSubKey(state.KeyPath, true))
                            {
                                SetRegistryValue(newKey, state);
                            }
                        }
                        return;
                    }

                    if (state.ValueType == "KEY_ABSENT" && state.ValueName != null)
                    {
                        key.DeleteValue(state.ValueName, false);
                    }
                    else if (state.ValueName != null)
                    {
                        SetRegistryValue(key, state);
                    }
                }
            }
            catch (SecurityException ex)
            {
                Debug.WriteLine($"SecurityException restoring {state.Hive}\\{state.KeyPath}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception restoring {state.Hive}\\{state.KeyPath}: {ex.Message}");
            }
        }

        private void SetRegistryValue(RegistryKey key, RegistryState state)
        {
            if (state.ValueData == null) return;
            JsonElement element = (JsonElement)state.ValueData;

            try
            {
                switch (state.ValueType)
                {
                    case "REG_DWORD":
                        key.SetValue(state.ValueName, element.GetInt32(), RegistryValueKind.DWord);
                        break;
                    case "REG_QWORD":
                        key.SetValue(state.ValueName, element.GetInt64(), RegistryValueKind.QWord);
                        break;
                    case "REG_SZ":
                    case "REG_EXPAND_SZ":
                        key.SetValue(state.ValueName, element.GetString() ?? "", state.ValueType == "REG_EXPAND_SZ" ? RegistryValueKind.ExpandString : RegistryValueKind.String);
                        break;
                    default:
                        Debug.WriteLine($"Skipping unsupported rollback type: {state.ValueType}");
                        break;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Failed to write unboxed value to registry: {ex.Message}");
            }
        }

        private RegistryKey GetHive(string hiveName)
        {
            return hiveName switch
            {
                "HKLM" => Registry.LocalMachine,
                "HKCU" => Registry.CurrentUser,
                "HKCR" => Registry.ClassesRoot,
                "HKU" => Registry.Users,
                "HKCC" => Registry.CurrentConfig,
                _ => throw new ArgumentException("Unknown hive", nameof(hiveName))
            };
        }

        private string GetRegistryTypeString(RegistryValueKind kind)
        {
            return kind switch
            {
                RegistryValueKind.DWord => "REG_DWORD",
                RegistryValueKind.QWord => "REG_QWORD",
                RegistryValueKind.String => "REG_SZ",
                RegistryValueKind.ExpandString => "REG_EXPAND_SZ",
                RegistryValueKind.MultiString => "REG_MULTI_SZ",
                RegistryValueKind.Binary => "REG_BINARY",
                _ => "UNKNOWN"
            };
        }

        private string GetLgpoValueString(RegistryState state)
        {
        if (state.ValueType == "KEY_ABSENT" || state.ValueData == null) return "DELETE";
        JsonElement element = (JsonElement)state.ValueData;

            return state.ValueType switch
            {
                "REG_DWORD" => $"DWORD:{element.GetInt32()}",
                "REG_QWORD" => $"QWORD:{element.GetInt64()}",
                "REG_SZ" or "REG_EXPAND_SZ" => $"SZ:{element.GetString() ?? ""}",
                _ => "DELETE"
            };
        }

        private void AppendLgpoBlock(StringBuilder sb, string directive, string keyPath, string valueName, string valueData)
        {
            sb.AppendLine(directive);
            sb.AppendLine(keyPath);
            sb.AppendLine(valueName);
            sb.AppendLine(valueData);
            sb.AppendLine();
        }

        private void RunLgpo(string lgpoContent)
        {
            string tempFile = Path.GetTempFileName();
            try
            {
                File.WriteAllText(tempFile, lgpoContent);
                RunProcess("lgpo.exe", $"/t \"{tempFile}\"");
            }
            finally
            {
                if (File.Exists(tempFile)) File.Delete(tempFile);
            }
        }

        private void RunProcess(string fileName, string args)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = args,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                
                using (var process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                    Debug.WriteLine($"{fileName} Output: {process.StandardOutput.ReadToEnd()}");
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception running {fileName}: {ex.Message}");
            }
        }

        private void ApplyTweaks()
        {
            // Direct Registry HKCU (TT-001 to TT-004)
            WriteRegistry("HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338389Enabled", 0, RegistryValueKind.DWord);
            WriteRegistry("HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SubscribedContent-338388Enabled", 0, RegistryValueKind.DWord);
            WriteRegistry("HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SystemPaneSuggestionsEnabled", 0, RegistryValueKind.DWord);
            WriteRegistry("HKCU", @"SOFTWARE\Microsoft\Windows\CurrentVersion\ContentDeliveryManager", "SoftLandingEnabled", 0, RegistryValueKind.DWord);

            // LGPO
            StringBuilder lgpoContent = new StringBuilder();
            AppendLgpoBlock(lgpoContent, "Computer", @"SYSTEM\CurrentControlSet\Services\WSearch", "Start", "DWORD:4");
            AppendLgpoBlock(lgpoContent, "Computer", @"SOFTWARE\Policies\Microsoft\Windows\Sandbox", "AllowSandbox", "DWORD:0");
            AppendLgpoBlock(lgpoContent, "Computer", @"SYSTEM\CurrentControlSet\Services\vmms", "Start", "DWORD:4");
            AppendLgpoBlock(lgpoContent, "Computer", @"SYSTEM\CurrentControlSet\Services\HvHost", "Start", "DWORD:4");
            AppendLgpoBlock(lgpoContent, "Computer", @"SYSTEM\CurrentControlSet\Services\SysMain", "Start", "DWORD:4");

            RunLgpo(lgpoContent.ToString());
            RunProcess("gpupdate.exe", "/force");

            // Service stops immediately after optimization write
            RunProcess("sc.exe", "stop WSearch");
            RunProcess("sc.exe", "stop vmms");
            RunProcess("sc.exe", "stop HvHost");
            RunProcess("sc.exe", "stop SysMain");

            // DISM Disables (WS-002, HV-003)
            RunProcess("dism.exe", "/Online /Disable-Feature /FeatureName:Containers-DisposableClientVM /NoRestart");
            RunProcess("dism.exe", "/Online /Disable-Feature /FeatureName:Microsoft-Hyper-V-All /NoRestart");
        }

        private void WriteRegistry(string hive, string keyPath, string valueName, object value, RegistryValueKind kind)
        {
            try
            {
                RegistryKey baseKey = GetHive(hive);
                using (RegistryKey key = baseKey.CreateSubKey(keyPath, true))
                {
                    key.SetValue(valueName, value, kind);
                }
            }
            catch (SecurityException ex)
            {
                Debug.WriteLine($"SecurityException writing {hive}\\{keyPath}: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Exception writing {hive}\\{keyPath}: {ex.Message}");
            }
        }

        private string ComputeEntriesHash(List<ManifestEntry> entries)
        {
            var options = new JsonSerializerOptions { WriteIndented = false, DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull };
            string json = JsonSerializer.Serialize(entries, options);
            
            using (var sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(json));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2"));
                }
                return builder.ToString();
            }
        }
    }
}
