---
title: "PDM Workflow Automation — Batch State Transitions"
type: recipe
layer: B
tasks: [pdm-workflow-automation, workflow-automation, data-management, recipe]
confidence: medium
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# PDM Workflow Automation — Batch State Transitions

**Difficulty:** Advanced
**Category:** data-management
**APIs Used:** IEdmVault5, IEdmFolder5, IEdmFile5, IEdmEnumeratorFile5, IEdmWorkflow5, IEdmTransition5
**Language:** C#
**Confidence:** MEDIUM — Requires a live PDM Professional vault installation for testing

> **IMPORTANT — This is NOT the SOLIDWORKS API.**
> This recipe uses the **SOLIDWORKS PDM Professional API** (formerly EPDM), which is an entirely separate API from the standard SOLIDWORKS modeling/geometry API (`SolidWorks.Interop.sldworks`). It requires a different assembly reference, a different entry point, and does not require SOLIDWORKS itself to be installed or running. Read the [API distinction section](#pdm-api-vs-solidworks-api) before proceeding.

---

## Use Case

You need to programmatically manage files inside a SOLIDWORKS PDM Professional vault: find files in a specific workflow state, transition them to a new state, update data card variables, and check files in/out. Typical scenarios include:

- Nightly release automation: transition all "In Review" files approved by a manager to "Released"
- Bulk metadata stamping: write a release date variable on every newly released file
- Integration with ERP/PLM: pull file state and variables for downstream systems
- Automated check-out/check-in as part of a build or export pipeline

---

## PDM API vs. SOLIDWORKS API

| Aspect | SOLIDWORKS API | PDM Professional API |
|---|---|---|
| Assembly / Package | `SolidWorks.Interop.sldworks` | `EPDM.Interop.epdm` (NuGet) or `EdmLib` (COM reference) |
| Entry point | `SldWorks` application object | `EdmVault5` / `IEdmVault5` |
| Requires SW installed? | Yes | No — only PDM client |
| Requires SW running? | Yes (in-process or via COM) | No |
| Scope | Geometry, features, drawings | Vault files, states, workflows, data cards |
| Authentication | Windows session via COM | `LoginAuto()` or explicit `Login()` |

The PDM API is a **standalone COM API** shipped with the SOLIDWORKS PDM Professional client. It operates entirely against the vault database/file server — SOLIDWORKS does not need to be open.

---

## Prerequisites

- SOLIDWORKS PDM Professional client installed on the machine running the code
- The machine must be logged in to (or able to reach) the PDM vault
- .NET Framework 4.x or .NET 5+ project
- NuGet package **EPDM.Interop.epdm** (preferred) **or** a COM reference to `EPDM 21.x Type Library` from the PDM client installation
- Vault name, folder path, and workflow/state names specific to your environment
- Windows account with sufficient PDM permissions to perform transitions

### Adding the Reference

**NuGet (recommended):**
```
Install-Package EPDM.Interop.epdm
```

**COM reference (legacy):**
Add reference → COM → search for "EPDM" → select the type library matching your PDM version.

---

## Code Example

### C# — Batch State Transition

```csharp
using System;
using System.Collections.Generic;
using EPDM.Interop.epdm;

/// <summary>
/// Automates PDM Professional workflow state transitions.
/// Does NOT require SOLIDWORKS to be installed or running.
/// </summary>
public class PdmWorkflowAutomation
{
    private IEdmVault5 _vault;

    // ---------------------------------------------------------------
    // 1. VAULT CONNECTION
    // ---------------------------------------------------------------

    /// <summary>
    /// Connects to a PDM vault using the current Windows session credentials.
    /// LoginAuto is preferred for automation — no password required.
    /// </summary>
    /// <param name="vaultName">The vault name (not a path — just the name, e.g. "MyVault")</param>
    public bool ConnectToVault(string vaultName)
    {
        try
        {
            // EdmVault5 is the concrete COM class; IEdmVault5 is the interface.
            // Higher-numbered versions (IEdmVault7, IEdmVault9, etc.) add capabilities
            // but IEdmVault5 covers the vast majority of automation scenarios.
            _vault = new EdmVault5();

            // LoginAuto: uses the current Windows session credentials.
            // hwnd = 0 means no parent window (headless / service context).
            // Use Login(user, password, vaultName) only when running as a different account.
            _vault.LoginAuto(vaultName, 0);

            Console.WriteLine($"Connected to vault: {vaultName}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Failed to connect to vault '{vaultName}': {ex.Message}");
            return false;
        }
    }

    // ---------------------------------------------------------------
    // 2. BATCH STATE TRANSITION
    // ---------------------------------------------------------------

    /// <summary>
    /// Finds all files in the given vault folder path that are in <paramref name="sourceState"/>
    /// and transitions them to <paramref name="targetState"/> via <paramref name="transitionName"/>.
    /// </summary>
    /// <param name="vaultFolderPath">
    ///   Vault-relative path using UNC notation: \\VaultName\FolderPath
    ///   e.g. @"\\MyVault\Projects\PartA"
    /// </param>
    /// <param name="sourceState">Workflow state name to match, e.g. "In Review"</param>
    /// <param name="transitionName">Name of the transition to execute, e.g. "Approve"</param>
    /// <param name="comment">Optional comment recorded in the version history</param>
    public void BatchTransitionFiles(
        string vaultFolderPath,
        string sourceState,
        string transitionName,
        string comment = "Automated transition")
    {
        if (_vault == null)
            throw new InvalidOperationException("Call ConnectToVault() before performing operations.");

        try
        {
            // GetFolderFromPath takes a vault UNC path: \\VaultName\...
            IEdmFolder5 folder = _vault.GetFolderFromPath(vaultFolderPath);

            if (folder == null)
            {
                Console.WriteLine($"Folder not found: {vaultFolderPath}");
                return;
            }

            // GetFileList returns an enumerator over files directly in this folder.
            // EdmFileFlags.EdmFileAll includes all file types (parts, assemblies, drawings, etc.)
            IEdmEnumeratorFile5 fileEnum = folder.GetFileList(EdmFileFlags.EdmFileAll);

            IEdmFile5 file;
            EdmSelItem position = new EdmSelItem();  // Position token — must be initialized

            int processed = 0;
            int transitioned = 0;

            while (fileEnum.GetNextFile(out file, ref position))
            {
                processed++;

                try
                {
                    // GetStateName returns the current workflow state of this file
                    string currentState = file.GetStateName(folder.ID);

                    Console.WriteLine($"  [{processed}] {file.Name} — state: {currentState}");

                    if (currentState == sourceState)
                    {
                        bool success = TransitionFile(file, folder.ID, transitionName, comment);
                        if (success)
                            transitioned++;
                    }
                }
                catch (Exception fileEx)
                {
                    // Log and continue — don't abort the batch on a single file failure
                    Console.WriteLine($"    ERROR processing '{file.Name}': {fileEx.Message}");
                }
            }

            Console.WriteLine($"\nProcessed {processed} files. Transitioned {transitioned} from '{sourceState}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Batch transition failed: {ex.Message}");
        }
    }

    /// <summary>
    /// Executes a named workflow transition on a single file.
    /// </summary>
    private bool TransitionFile(IEdmFile5 file, int folderId, string transitionName, string comment)
    {
        try
        {
            // GetWorkflow returns the workflow object for this file
            IEdmWorkflow5 workflow = file.GetWorkflow(folderId) as IEdmWorkflow5;

            if (workflow == null)
            {
                Console.WriteLine($"    No workflow found for '{file.Name}'");
                return false;
            }

            // GetTransitionList returns an array of IEdmTransition5 objects available
            // from the file's current state. Only transitions the current user has
            // permission to execute will appear here.
            object[] transitions = workflow.GetTransitionList(file.GetLockedFolderID());

            if (transitions == null || transitions.Length == 0)
            {
                Console.WriteLine($"    No available transitions for '{file.Name}'");
                return false;
            }

            // Find the named transition
            IEdmTransition5 targetTransition = null;
            foreach (object t in transitions)
            {
                IEdmTransition5 trans = t as IEdmTransition5;
                if (trans != null && trans.Name == transitionName)
                {
                    targetTransition = trans;
                    break;
                }
            }

            if (targetTransition == null)
            {
                Console.WriteLine($"    Transition '{transitionName}' not found or not permitted for '{file.Name}'");
                return false;
            }

            // Execute performs the state change and records the comment in version history.
            // The int[] parameter is an array of file version IDs — pass null to use latest.
            targetTransition.Execute(file, folderId, comment);

            Console.WriteLine($"    Transitioned '{file.Name}' via '{transitionName}'");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"    Transition failed for '{file.Name}': {ex.Message}");
            return false;
        }
    }

    // ---------------------------------------------------------------
    // 3. DATA CARD VARIABLES
    // ---------------------------------------------------------------

    /// <summary>
    /// Reads a data card variable value from a file.
    /// Data card variables are vault-side metadata, separate from SOLIDWORKS custom properties
    /// (though they can be mapped to sync with each other in the PDM admin tool).
    /// </summary>
    /// <param name="file">The PDM file object</param>
    /// <param name="folderId">ID of the folder containing the file</param>
    /// <param name="variableName">Data card variable name, e.g. "Description"</param>
    /// <param name="configurationName">
    ///   Configuration name, or "" for the default/document-level variable.
    ///   Use "@" for the default configuration in SOLIDWORKS files.
    /// </param>
    public string GetDataCardVariable(IEdmFile5 file, int folderId, string variableName, string configurationName = "")
    {
        try
        {
            // GetVariableValue: (variableName, configurationName, folderId)
            // Returns object — cast to string. Returns null if variable does not exist.
            object value = file.GetVariableValue(variableName, configurationName, folderId);
            return value?.ToString() ?? "";
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading variable '{variableName}' from '{file.Name}': {ex.Message}");
            return "";
        }
    }

    /// <summary>
    /// Writes a data card variable value to a file.
    /// The file does NOT need to be checked out to write data card variables —
    /// variable writes go directly to the vault database.
    /// </summary>
    public bool SetDataCardVariable(IEdmFile5 file, int folderId, string variableName, string value, string configurationName = "")
    {
        try
        {
            // SetVariableValue: (variableName, configurationName, value, folderId)
            file.SetVariableValue(variableName, configurationName, value, folderId);
            Console.WriteLine($"Set '{variableName}' = '{value}' on '{file.Name}'");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error writing variable '{variableName}' on '{file.Name}': {ex.Message}");
            return false;
        }
    }

    // ---------------------------------------------------------------
    // 4. CHECK OUT / CHECK IN
    // ---------------------------------------------------------------

    /// <summary>
    /// Checks out (locks) a file so it can be modified.
    /// Only one user can hold a lock at a time. Check the IsLocked property first.
    /// </summary>
    public bool CheckOutFile(IEdmFile5 file, int folderId, string localPath)
    {
        try
        {
            if (file.IsLocked)
            {
                Console.WriteLine($"'{file.Name}' is already checked out by another user.");
                return false;
            }

            // LockFile: (hwnd, folderId)
            // hwnd = 0 for headless automation. PDM will silently lock the file.
            file.LockFile(folderId, 0);

            Console.WriteLine($"Checked out '{file.Name}' to: {file.GetLocalPath(folderId)}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Check-out failed for '{file.Name}': {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Checks in (unlocks) a file, creating a new version in the vault.
    /// The local file must have been modified and saved before calling this.
    /// </summary>
    public bool CheckInFile(IEdmFile5 file, int folderId, string versionComment)
    {
        try
        {
            if (!file.IsLocked)
            {
                Console.WriteLine($"'{file.Name}' is not checked out.");
                return false;
            }

            // UnlockFile: (hwnd, folderId, comment, flags)
            // EdmUnlockFileFlags.EdmUnlock_KeepCheckedOut = 0 — releases the lock
            file.UnlockFile(0, versionComment, (int)EdmUnlockFileFlags.EdmUnlock_KeepCheckedOut, folderId);

            Console.WriteLine($"Checked in '{file.Name}' with comment: {versionComment}");
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Check-in failed for '{file.Name}': {ex.Message}");
            return false;
        }
    }

    // ---------------------------------------------------------------
    // 5. FILE REFERENCES (WHERE-USED / CONTAINS)
    // ---------------------------------------------------------------

    /// <summary>
    /// Gets all files that reference (use) this file — i.e. assemblies containing this part.
    /// </summary>
    public List<string> GetWhereUsed(IEdmFile5 file)
    {
        var results = new List<string>();

        try
        {
            // GetWhereUsedList returns an enumerator of IEdmReference5 objects
            IEdmReference5 refEnum = file.GetWhereUsedList() as IEdmReference5;

            if (refEnum == null)
                return results;

            // Iterate through parent references
            IEdmFile5 parentFile;
            IEdmFolder5 parentFolder;

            while (refEnum.GetNextFile(out parentFile, out parentFolder))
            {
                string path = parentFile.GetLocalPath(parentFolder.ID);
                results.Add(path);
                Console.WriteLine($"  Used by: {path}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetWhereUsed failed for '{file.Name}': {ex.Message}");
        }

        return results;
    }

    /// <summary>
    /// Gets all files referenced by this file — i.e. parts/subassemblies inside an assembly.
    /// </summary>
    public List<string> GetContainedFiles(IEdmFile5 file, int folderId)
    {
        var results = new List<string>();

        try
        {
            // GetReferenceList returns files that this file depends on (children)
            IEdmReference5 refEnum = file.GetReferenceList(folderId) as IEdmReference5;

            if (refEnum == null)
                return results;

            IEdmFile5 childFile;
            IEdmFolder5 childFolder;

            while (refEnum.GetNextFile(out childFile, out childFolder))
            {
                string path = childFile.GetLocalPath(childFolder.ID);
                results.Add(path);
                Console.WriteLine($"  Contains: {path}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"GetContainedFiles failed for '{file.Name}': {ex.Message}");
        }

        return results;
    }
}

// ========== USAGE EXAMPLE ==========

public class Program
{
    public static void Main()
    {
        var pdm = new PdmWorkflowAutomation();

        // Step 1: Connect — uses Windows session credentials, no password needed
        if (!pdm.ConnectToVault("MyVault"))
        {
            Console.WriteLine("Aborting: could not connect to vault.");
            return;
        }

        // Step 2: Batch transition all "In Review" files to "Released"
        // Vault paths use UNC format: \\VaultName\FolderPath
        pdm.BatchTransitionFiles(
            vaultFolderPath: @"\\MyVault\Projects\PartA",
            sourceState: "In Review",
            transitionName: "Approve",
            comment: "Batch approved by automation script"
        );

        // Step 3: Example — read and write a data card variable on a specific file
        // (In practice, IEdmFile5 is obtained from an enumerator as shown in BatchTransitionFiles)
        // IEdmFile5 someFile = ...;
        // int someFolderId = ...;
        // string desc = pdm.GetDataCardVariable(someFile, someFolderId, "Description");
        // pdm.SetDataCardVariable(someFile, someFolderId, "ReleaseDate", DateTime.Now.ToString("yyyy-MM-dd"));

        Console.WriteLine("Done.");
    }
}
```

---

## How It Works

1. **`EdmVault5` / `IEdmVault5`** — The root COM object for all PDM API operations. Equivalent to `SldWorks` in the modeling API. All other objects are obtained through the vault.

2. **`LoginAuto(vaultName, hwnd)`** — Authenticates using the current Windows user session. No password required. Preferred for services and scheduled tasks. Use `Login(user, password, vaultName)` only when running under a different account.

3. **`IEdmFolder5.GetFileList(EdmFileFlags)`** — Returns an `IEdmEnumeratorFile5` over the files directly inside a folder. `EdmFileAll` includes all file types. Use `EdmFileIncludeSubFolders` to recurse into subdirectories.

4. **`IEdmFile5.GetStateName(folderId)`** — Returns the current workflow state name. The `folderId` is required because a file can theoretically exist in multiple folders (though this is rare in practice).

5. **`IEdmWorkflow5.GetTransitionList()`** — Returns only the transitions available to the current user from the file's current state. Transitions the user lacks permission for will not appear.

6. **`IEdmTransition5.Execute()`** — Performs the state change. Records the comment in the file's version history. This is the PDM equivalent of clicking a transition button in the PDM Task Host.

7. **`GetVariableValue` / `SetVariableValue`** — Read and write data card fields. These operate on the vault database directly — no file checkout required. Configuration name `""` targets the document-level card; `"@"` targets the default SOLIDWORKS configuration.

8. **`LockFile` / `UnlockFile`** — Check a file out (create a local writable copy) and check it back in (create a new vault version). `hwnd = 0` suppresses all UI dialogs for headless use.

---

## Common Pitfalls

- **Problem:** `LoginAuto` throws "Vault not found" or access denied
  - **Fix:** The vault name must be the short vault name (e.g. `"MyVault"`), not a file path. The PDM client must be installed and the vault must be attached on this machine. Run PDM Administration and verify the vault is listed.

- **Problem:** `GetFolderFromPath` returns null
  - **Fix:** Vault paths must use the UNC format `\\VaultName\FolderPath` with the vault name matching exactly. Confirm the path in the PDM File Explorer.

- **Problem:** `GetTransitionList` returns an empty array even though transitions exist
  - **Fix:** The logged-in user may not have permission to perform any transitions from the current state. Check permissions in PDM Administration > Users/Groups > Workflow Permissions. Also verify the file is actually in the expected state.

- **Problem:** `SetVariableValue` throws "variable not found"
  - **Fix:** Variable names are case-sensitive and must match the data card variable name exactly, not the display label. Check the variable name in PDM Administration > Data Cards.

- **Problem:** `LockFile` throws "file is already locked"
  - **Fix:** Check `file.IsLocked` and `file.GetLockedUserName()` before attempting checkout. In automation, either skip locked files or implement a retry/notification strategy.

- **Problem:** Code compiles but throws `COMException` at runtime
  - **Fix:** The EPDM.Interop.epdm version must match the PDM client version installed on the machine. Mismatched interop assemblies are the most common cause of runtime COM errors.

- **Problem:** `EdmUnlockFileFlags` enum values are wrong at runtime
  - **Fix:** Flag values vary between PDM API versions. Check the EPDM type library for the exact values in your version, or use integer literals if needed.

---

## Variations

### Variation 1: Recurse Into Subfolders
```csharp
public void TransitionFilesRecursive(string vaultFolderPath, string sourceState, string transitionName)
{
    IEdmFolder5 folder = _vault.GetFolderFromPath(vaultFolderPath);
    if (folder == null) return;

    // Process files in this folder
    BatchTransitionFiles(vaultFolderPath, sourceState, transitionName);

    // Recurse into subfolders
    IEdmEnumeratorFolder5 subFolderEnum = folder.GetFolderList();
    IEdmFolder5 subFolder;
    EdmSelItem pos = new EdmSelItem();

    while (subFolderEnum.GetNextFolder(out subFolder, ref pos))
    {
        // GetVaultPath returns the \\VaultName\... path for the folder
        TransitionFilesRecursive(subFolder.LocalPath, sourceState, transitionName);
    }
}
```

### Variation 2: Stamp Release Date on All Transitioned Files
```csharp
// After performing the transition, write today's date to the data card
public void StampReleaseDate(IEdmFile5 file, int folderId)
{
    string today = DateTime.UtcNow.ToString("yyyy-MM-dd");
    SetDataCardVariable(file, folderId, "ReleaseDate", today);
    SetDataCardVariable(file, folderId, "ReleasedBy", Environment.UserName);
}
```

### Variation 3: Explicit Login (Non-Windows-Auth Scenarios)
```csharp
// Use when running as a service account with different credentials
_vault.Login("pdm-service-user", "password", "MyVault");
// WARNING: avoid hardcoding credentials — read from environment variables or a secrets manager
```

### Variation 4: Check File Version Before Transitioning
```csharp
// Only transition files at a specific version or newer
IEdmFileVersion5 latestVersion = file.GetVersion(0) as IEdmFileVersion5;  // 0 = latest
if (latestVersion != null && latestVersion.VersionNo >= minimumVersion)
{
    TransitionFile(file, folderId, transitionName, comment);
}
```

---

## Testing Notes

Because the PDM API requires a live vault, unit testing in isolation is not straightforward. Recommended approach:

1. **Use a test vault** — Set up a dedicated PDM vault with representative workflow states and test files. Never run automation scripts against the production vault without thorough testing.
2. **Verify permissions first** — Log in as the automation account and manually confirm it can see the expected transitions in PDM File Explorer before running code.
3. **Log aggressively** — The API gives sparse error messages. Log every file name, state, and transition attempt so you can diagnose failures post-run.
4. **Test with a single file** — Before running a batch, test with one known file. Confirm the state change appears in PDM's version history.

---

## Related Recipes

- [get-set-custom-properties.md](../document-management/get-set-custom-properties.md) — SOLIDWORKS document custom properties (different from PDM data card variables, but often synced)
- [open-save-document.md](../document-management/open-save-document.md) — Opening SOLIDWORKS files; useful when combining PDM checkout with geometry operations
