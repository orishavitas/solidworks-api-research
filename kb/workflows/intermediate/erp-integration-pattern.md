---
title: "ERP Integration Pattern"
type: workflow
layer: B
tasks: [erp-integration-pattern, integration-pattern, intermediate, workflow]
confidence: unknown
sw_checked: none
verified_sw2021: false
status: unverified
compiles_csharp5: unknown
---

# ERP Integration Pattern

**Complexity:** Moderate
**Typical Implementation Time:** 10-16 hours
**Use When:** Syncing SOLIDWORKS part data with enterprise systems (SAP, Oracle, NetSuite, etc.)

## Overview

An ERP integration synchronizes SOLIDWORKS metadata with enterprise resource planning systems. This typically involves:
1. Reading SOLIDWORKS properties and geometry data
2. Transforming data to ERP schema
3. Pushing updates to ERP via API or database

The pattern shown here is a generic framework that works with any ERP system; specific implementations depend on your ERP's API.

Key characteristic: One-way sync (SOLIDWORKS → ERP) or bidirectional (SOLIDWORKS ↔ ERP).

## Architecture

```
SOLIDWORKS Document
    ↓
Property Extractor
    ├─ Part Number
    ├─ Description
    ├─ Material
    ├─ Weight
    └─ Custom properties
    ↓
Data Transformer
    (map to ERP schema)
    ↓
ERP Connector
    ├─ REST API
    ├─ SOAP/Web Service
    ├─ Direct Database
    └─ FTP/File Exchange
    ↓
ERP System (SAP, Oracle, etc.)
    └─ Update/Create Material Master
```

## Step-by-Step Implementation

### Step 1: Define Data Model

**Goal:** Create classes that represent both SOLIDWORKS and ERP data.

```csharp
/// <summary>
/// Represents part data extracted from SOLIDWORKS.
/// </summary>
public class SolidWorksPartData
{
    public string FilePath { get; set; }
    public string Title { get; set; }
    public string PartNumber { get; set; }
    public string Description { get; set; }
    public string Material { get; set; }
    public double Weight { get; set; }  // kg
    public double Volume { get; set; }  // cm³
    public DateTime CreatedDate { get; set; }
    public DateTime ModifiedDate { get; set; }
    public Dictionary<string, string> CustomProperties { get; set; }
}

/// <summary>
/// Represents part record in ERP system.
/// Map from SOLIDWORKS data to ERP schema.
/// </summary>
public class ERPPartRecord
{
    public string MaterialNumber { get; set; }  // SAP: MATNR
    public string Description { get; set; }
    public string MaterialType { get; set; }    // SAP: MTART
    public string BaseUnit { get; set; }        // SAP: MEINS (KG, PC, etc.)
    public decimal GrossWeight { get; set; }
    public string WeightUnit { get; set; }
    public string Plant { get; set; }
    public string SupplierCode { get; set; }
    public DateTime CreatedDate { get; set; }
    public Dictionary<string, object> CustomFields { get; set; }
}
```

### Step 2: Extract Part Data from SOLIDWORKS

**Goal:** Read properties, geometry data, and custom fields from a document.

**Key APIs:** `GetCustomInfo()`, `GetMassProperties()`, File info

```csharp
public class SolidWorksDataExtractor
{
    private ISldWorks _swApp;
    private ILog _logger;

    public SolidWorksDataExtractor(ISldWorks swApp, ILog logger)
    {
        _swApp = swApp;
        _logger = logger;
    }

    /// <summary>
    /// Extract all relevant data from an open SOLIDWORKS document.
    /// </summary>
    public SolidWorksPartData ExtractPartData(IModelDoc2 swDoc)
    {
        try
        {
            var data = new SolidWorksPartData
            {
                FilePath = swDoc.GetPathName(),
                Title = swDoc.GetTitle(),
                PartNumber = ReadProperty(swDoc, "PartNumber") ?? Path.GetFileNameWithoutExtension(swDoc.GetPathName()),
                Description = ReadProperty(swDoc, "Description") ?? "",
                Material = ReadProperty(swDoc, "Material") ?? "Unknown",
                Weight = ExtractWeight(swDoc),
                Volume = ExtractVolume(swDoc),
                CreatedDate = File.GetCreationTime(swDoc.GetPathName()),
                ModifiedDate = File.GetLastWriteTime(swDoc.GetPathName()),
                CustomProperties = ExtractAllCustomProperties(swDoc)
            };

            _logger.Information($"Extracted data for {data.PartNumber}");
            return data;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to extract part data: {ex.Message}");
            throw;
        }
    }

    private string ReadProperty(IModelDoc2 swDoc, string propertyName)
    {
        try
        {
            object value = swDoc.GetCustomInfo(propertyName);
            return value?.ToString();
        }
        catch
        {
            return null;
        }
    }

    private Dictionary<string, string> ExtractAllCustomProperties(IModelDoc2 swDoc)
    {
        var props = new Dictionary<string, string>();

        try
        {
            object[] propNames = (object[])swDoc.GetCustomInfoNames();
            if (propNames != null)
            {
                foreach (string propName in propNames)
                {
                    object value = swDoc.GetCustomInfo(propName);
                    props[propName] = value?.ToString() ?? "";
                }
            }
        }
        catch (Exception ex)
        {
            _logger.Warning($"Failed to extract all properties: {ex.Message}");
        }

        return props;
    }

    private double ExtractWeight(IModelDoc2 swDoc)
    {
        try
        {
            if (swDoc.GetType() == (int)swDocumentTypes_e.swDocPART)
            {
                var partDoc = (IPartDoc)swDoc;
                var massProps = partDoc.GetMassProperties(0);

                if (massProps != null && massProps.Length > 1)
                {
                    return (double)massProps[1];  // Mass in current units
                }
            }

            return 0;
        }
        catch
        {
            return 0;
        }
    }

    private double ExtractVolume(IModelDoc2 swDoc)
    {
        try
        {
            if (swDoc.GetType() == (int)swDocumentTypes_e.swDocPART)
            {
                var partDoc = (IPartDoc)swDoc;
                var massProps = partDoc.GetMassProperties(0);

                if (massProps != null && massProps.Length > 2)
                {
                    return (double)massProps[2];  // Volume
                }
            }

            return 0;
        }
        catch
        {
            return 0;
        }
    }
}
```

### Step 3: Data Transformer

**Goal:** Map SOLIDWORKS data to ERP schema.

**Key:** Handle unit conversion, field mapping, validation

```csharp
public class DataTransformer
{
    private ILog _logger;

    public DataTransformer(ILog logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Transform SOLIDWORKS data to ERP schema.
    /// Customize mapping based on your ERP's requirements.
    /// </summary>
    public ERPPartRecord TransformToERP(SolidWorksPartData swData)
    {
        try
        {
            var erpData = new ERPPartRecord
            {
                MaterialNumber = swData.PartNumber.ToUpper(),  // SAP expects uppercase
                Description = TruncateToLength(swData.Description, 40),  // SAP limit
                MaterialType = DetermineMaterialType(swData.Material),
                BaseUnit = "KG",
                GrossWeight = ConvertWeight(swData.Weight),
                WeightUnit = "KG",
                Plant = GetPlantCode(swData),
                SupplierCode = ExtractSupplierCode(swData),
                CreatedDate = swData.CreatedDate,
                CustomFields = new Dictionary<string, object>
                {
                    { "SOLIDWORKS_PATH", swData.FilePath },
                    { "VOLUME", swData.Volume },
                    { "MATERIAL", swData.Material }
                }
            };

            _logger.Information($"Transformed {swData.PartNumber} to ERP format");
            return erpData;
        }
        catch (Exception ex)
        {
            _logger.Error($"Transform failed: {ex.Message}");
            throw;
        }
    }

    private string DetermineMaterialType(string material)
    {
        // Map material to SAP MTART codes
        return material?.Contains("Steel") == true ? "FERT" : "ROH";
    }

    private decimal ConvertWeight(double weightKg)
    {
        // Convert to ERP unit if needed (example: SAP uses 3 decimals)
        return (decimal)Math.Round(weightKg, 3);
    }

    private string TruncateToLength(string text, int maxLength)
    {
        if (string.IsNullOrEmpty(text)) return "";
        return text.Length > maxLength ? text.Substring(0, maxLength) : text;
    }

    private string GetPlantCode(SolidWorksPartData swData)
    {
        // Determine plant from part number or property
        // Example: parts starting with "NA_" go to plant NA01
        if (swData.PartNumber.StartsWith("NA_")) return "NA01";
        if (swData.PartNumber.StartsWith("EU_")) return "EU01";
        return "DEFAULT";
    }

    private string ExtractSupplierCode(SolidWorksPartData swData)
    {
        // Extract supplier from custom property or part number
        return swData.CustomProperties.TryGetValue("Supplier", out var supplier)
            ? supplier
            : "INTERNAL";
    }
}
```

### Step 4: ERP Connector (Generic)

**Goal:** Abstract ERP connection logic.

```csharp
/// <summary>
/// Abstract base for ERP connectors.
/// Implement for specific ERP systems (SAP, Oracle, etc.).
/// </summary>
public abstract class ERPConnector
{
    protected ILog _logger;

    protected ERPConnector(ILog logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Connect to ERP system (authenticate, etc.).
    /// </summary>
    public abstract bool Connect(string connectionString);

    /// <summary>
    /// Push part data to ERP (create or update).
    /// </summary>
    public abstract bool UpsertPart(ERPPartRecord part);

    /// <summary>
    /// Get part from ERP by material number.
    /// </summary>
    public abstract ERPPartRecord GetPart(string materialNumber);

    /// <summary>
    /// Disconnect from ERP.
    /// </summary>
    public abstract void Disconnect();
}

/// <summary>
/// Example: ERP connector via REST API.
/// </summary>
public class ERPRestApiConnector : ERPConnector
{
    private readonly string _baseUrl;
    private readonly HttpClient _httpClient;

    public ERPRestApiConnector(string baseUrl, ILog logger) : base(logger)
    {
        _baseUrl = baseUrl;
        _httpClient = new HttpClient();
    }

    public override bool Connect(string connectionString)
    {
        // Parse connection string for auth token, etc.
        // Example: "token=xyz123;endpoint=https://sap-api.company.com"
        try
        {
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"Bearer {ExtractToken(connectionString)}");
            _logger.Information("Connected to ERP REST API");
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error($"Failed to connect: {ex.Message}");
            return false;
        }
    }

    public override bool UpsertPart(ERPPartRecord part)
    {
        try
        {
            // Serialize to JSON
            var json = JsonConvert.SerializeObject(part);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            // POST to ERP
            var response = _httpClient.PostAsync($"{_baseUrl}/materials", content).Result;

            if (response.IsSuccessStatusCode)
            {
                _logger.Information($"Successfully upserted {part.MaterialNumber}");
                return true;
            }
            else
            {
                _logger.Error($"ERP API error: {response.StatusCode} - {response.Content.ReadAsStringAsync().Result}");
                return false;
            }
        }
        catch (Exception ex)
        {
            _logger.Error($"Upsert failed: {ex.Message}");
            return false;
        }
    }

    public override ERPPartRecord GetPart(string materialNumber)
    {
        try
        {
            var response = _httpClient.GetAsync($"{_baseUrl}/materials/{materialNumber}").Result;

            if (response.IsSuccessStatusCode)
            {
                string json = response.Content.ReadAsStringAsync().Result;
                return JsonConvert.DeserializeObject<ERPPartRecord>(json);
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.Error($"Get part failed: {ex.Message}");
            return null;
        }
    }

    public override void Disconnect()
    {
        _httpClient?.Dispose();
    }

    private string ExtractToken(string connectionString)
    {
        var parts = connectionString.Split(';');
        var tokenPart = parts.FirstOrDefault(p => p.StartsWith("token="));
        return tokenPart?.Substring("token=".Length) ?? "";
    }
}

/// <summary>
/// Example: Direct database connector (SQL Server, Oracle).
/// </summary>
public class ERPDatabaseConnector : ERPConnector
{
    private SqlConnection _connection;

    public ERPDatabaseConnector(ILog logger) : base(logger) { }

    public override bool Connect(string connectionString)
    {
        try
        {
            _connection = new SqlConnection(connectionString);
            _connection.Open();
            _logger.Information("Connected to ERP database");
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error($"Database connection failed: {ex.Message}");
            return false;
        }
    }

    public override bool UpsertPart(ERPPartRecord part)
    {
        try
        {
            string query = @"
                MERGE INTO Materials AS target
                USING (SELECT @MatNr AS MATNR) AS source
                ON target.MATNR = source.MATNR
                WHEN MATCHED THEN UPDATE SET
                    MAKTX = @Desc,
                    GRTGE = @Weight,
                    GEWEI = @WeightUnit
                WHEN NOT MATCHED THEN INSERT
                    (MATNR, MAKTX, GRTGE, GEWEI)
                VALUES
                    (@MatNr, @Desc, @Weight, @WeightUnit);";

            using (var cmd = new SqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@MatNr", part.MaterialNumber);
                cmd.Parameters.AddWithValue("@Desc", part.Description);
                cmd.Parameters.AddWithValue("@Weight", part.GrossWeight);
                cmd.Parameters.AddWithValue("@WeightUnit", part.WeightUnit);

                cmd.ExecuteNonQuery();
            }

            _logger.Information($"Successfully upserted {part.MaterialNumber}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error($"Upsert failed: {ex.Message}");
            return false;
        }
    }

    public override ERPPartRecord GetPart(string materialNumber)
    {
        try
        {
            string query = "SELECT MATNR, MAKTX, GRTGE FROM Materials WHERE MATNR = @MatNr";

            using (var cmd = new SqlCommand(query, _connection))
            {
                cmd.Parameters.AddWithValue("@MatNr", materialNumber);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new ERPPartRecord
                        {
                            MaterialNumber = reader["MATNR"].ToString(),
                            Description = reader["MAKTX"].ToString(),
                            GrossWeight = (decimal)reader["GRTGE"]
                        };
                    }
                }
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.Error($"Get part failed: {ex.Message}");
            return null;
        }
    }

    public override void Disconnect()
    {
        _connection?.Close();
        _connection?.Dispose();
    }
}
```

### Step 5: Orchestration

**Goal:** Tie together the pipeline: extract → transform → sync.

```csharp
public class ERPSyncOrchestrator
{
    private readonly SolidWorksDataExtractor _extractor;
    private readonly DataTransformer _transformer;
    private readonly ERPConnector _erpConnector;
    private readonly ILog _logger;

    public ERPSyncOrchestrator(
        ISldWorks swApp,
        ERPConnector erpConnector,
        ILog logger)
    {
        _extractor = new SolidWorksDataExtractor(swApp, logger);
        _transformer = new DataTransformer(logger);
        _erpConnector = erpConnector;
        _logger = logger;
    }

    /// <summary>
    /// Sync a single SOLIDWORKS document to ERP.
    /// </summary>
    public bool SyncDocument(IModelDoc2 swDoc)
    {
        try
        {
            // 1. Extract
            var swData = _extractor.ExtractPartData(swDoc);

            // 2. Transform
            var erpData = _transformer.TransformToERP(swData);

            // 3. Validate
            if (!ValidateERPData(erpData))
            {
                _logger.Error($"Validation failed for {erpData.MaterialNumber}");
                return false;
            }

            // 4. Sync
            if (!_erpConnector.UpsertPart(erpData))
            {
                _logger.Error($"ERP sync failed for {erpData.MaterialNumber}");
                return false;
            }

            _logger.Information($"Successfully synced {erpData.MaterialNumber} to ERP");
            return true;
        }
        catch (Exception ex)
        {
            _logger.Error($"Sync error: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// Sync batch of SOLIDWORKS files.
    /// </summary>
    public int SyncBatch(List<string> filePaths, ISldWorks swApp)
    {
        int successCount = 0;

        foreach (string filePath in filePaths)
        {
            try
            {
                int errors = 0;
                int warnings = 0;

                IModelDoc2 swDoc = swApp.OpenDoc6(
                    filePath,
                    (int)swDocumentTypes_e.swDocNONE,
                    (int)swOpenDocOptions_e.swOpenDocOptions_Silent,
                    "",
                    ref errors,
                    ref warnings);

                if (swDoc != null)
                {
                    if (SyncDocument(swDoc))
                    {
                        successCount++;
                    }

                    swApp.CloseDoc(swDoc.GetTitle());
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"Failed to sync {Path.GetFileName(filePath)}: {ex.Message}");
            }
        }

        return successCount;
    }

    private bool ValidateERPData(ERPPartRecord erpData)
    {
        // Validate required fields
        if (string.IsNullOrEmpty(erpData.MaterialNumber))
        {
            _logger.Warning("Material number is empty");
            return false;
        }

        if (erpData.GrossWeight < 0)
        {
            _logger.Warning($"Invalid weight: {erpData.GrossWeight}");
            return false;
        }

        return true;
    }
}
```

### Step 6: Configuration & Main Entry Point

**Goal:** Configure and run the sync.

```csharp
// appsettings.json
{
  "Logging": {
    "LogLevel": "Information"
  },
  "ERP": {
    "Type": "RestApi",  // or "Database"
    "Endpoint": "https://sap-api.company.com",
    "ConnectionString": "token=xyz123;..."
  },
  "SOLIDWORKS": {
    "InputFolder": "C:\\sw_files"
  }
}

// Program.cs
class Program
{
    static void Main(string[] args)
    {
        var config = LoadConfiguration("appsettings.json");
        var logger = ConfigureLogging(config);

        try
        {
            // Connect to SOLIDWORKS
            var swApp = new SolidWorksConnectionManager(logger).GetSolidWorksInstance();

            // Create ERP connector based on config
            ERPConnector erpConnector = config["ERP:Type"] == "RestApi"
                ? (ERPConnector)new ERPRestApiConnector(config["ERP:Endpoint"], logger)
                : new ERPDatabaseConnector(logger);

            if (!erpConnector.Connect(config["ERP:ConnectionString"]))
            {
                logger.Fatal("Failed to connect to ERP");
                return;
            }

            // Create orchestrator
            var orchestrator = new ERPSyncOrchestrator(swApp, erpConnector, logger);

            // Get files to sync
            var files = Directory.GetFiles(config["SOLIDWORKS:InputFolder"], "*.SLD*").ToList();

            // Sync all files
            int successCount = orchestrator.SyncBatch(files, swApp);

            logger.Information($"Sync complete: {successCount}/{files.Count} successful");
        }
        catch (Exception ex)
        {
            logger.Fatal($"Unhandled error: {ex.Message}");
        }
    }
}
```

## Error Handling Strategy

| Scenario | Detection | Recovery |
|----------|-----------|----------|
| ERP connection fails | Connect() returns false | Retry with backoff, log credentials issue |
| Part already in ERP | Upsert returns conflict | Update instead of insert (MERGE handles) |
| Validation fails | ValidateERPData() returns false | Log field errors, skip part |
| Network timeout | HTTP request times out | Retry 3x, then mark for manual sync |
| Data transformation error | Transform throws | Log raw data, mark part for review |

## Performance Considerations

- **Batch size:** Sync in chunks of 50-100 parts (not all at once)
- **Error recovery:** Implement checkpointing (track synced parts to avoid re-syncing)
- **Rate limiting:** Respect ERP API rate limits (add delays between requests)
- **Network:** Run on same network as ERP database/API for performance

## Testing Checklist

- [ ] Extract data from test part and verify all fields populated
- [ ] Transform data and verify ERP schema compliance
- [ ] Connect to test ERP environment
- [ ] Upsert single part and verify in ERP
- [ ] Test update of existing part
- [ ] Batch sync 100 parts and verify counts
- [ ] Test error handling (invalid part number, missing properties)
- [ ] Verify data transformation with special characters
- [ ] Test connection retry logic

## Common Variations

**Variation 1: Bidirectional Sync**
```csharp
// Pull from ERP and update SOLIDWORKS properties
var erpPart = _erpConnector.GetPart(swData.PartNumber);
if (erpPart != null && erpPart.GrossWeight > 0)
{
    swDoc.SetCustomInfo("ERPWeight", erpPart.GrossWeight.ToString());
}
```

**Variation 2: Event-Triggered Sync**
```csharp
// In add-in OnSave event
private int OnSave()
{
    var swDoc = _swApp.ActiveDoc;
    _erpOrchestrator.SyncDocument(swDoc);
    return 1;
}
```

**Variation 3: Audit Trail**
```csharp
// Log all sync operations for compliance
var auditLog = new List<SyncAuditRecord>();
var record = new SyncAuditRecord
{
    PartNumber = part.MaterialNumber,
    Timestamp = DateTime.Now,
    Action = "UPSERT",
    Status = result ? "SUCCESS" : "FAILED"
};
auditLog.Add(record);
```
